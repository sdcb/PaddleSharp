using Sdcb.PaddleInference;
using System;
using System.Collections.Concurrent;

namespace Sdcb.PaddleOCR;

/// <summary>
/// Reuses clones of one root predictor across calls. A call rents an idle clone, or clones the root when none is idle,
/// and returns it afterwards, so concurrent callers still get one predictor each while sequential callers keep running
/// on the same warmed-up predictor instead of cloning (and, on the GPU, re-tuning kernels) for every call.
/// The root predictor itself never runs.
/// </summary>
internal sealed class PredictorPool : IDisposable
{
    private readonly PaddlePredictor _root;
    private readonly ConcurrentBag<PaddlePredictor> _idle = new();
    private readonly object _cloneLock = new();
    private volatile bool _disposed;

    public PredictorPool(PaddlePredictor root)
    {
        _root = root;
    }

    public PaddlePredictor Root => _root;

    public Lease Rent()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(PredictorPool));
        if (_idle.TryTake(out PaddlePredictor? predictor)) return new Lease(this, predictor);
        lock (_cloneLock)
        {
            return new Lease(this, _root.Clone());
        }
    }

    private void Return(PaddlePredictor predictor)
    {
        if (_disposed)
        {
            predictor.Dispose();
            return;
        }
        _idle.Add(predictor);
        if (_disposed && _idle.TryTake(out PaddlePredictor? late)) late.Dispose();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        while (_idle.TryTake(out PaddlePredictor? predictor)) predictor.Dispose();
        _root.Dispose();
    }

    public readonly struct Lease : IDisposable
    {
        private readonly PredictorPool _pool;

        public PaddlePredictor Predictor { get; }

        internal Lease(PredictorPool pool, PaddlePredictor predictor)
        {
            _pool = pool;
            Predictor = predictor;
        }

        public void Dispose() => _pool.Return(Predictor);
    }
}
