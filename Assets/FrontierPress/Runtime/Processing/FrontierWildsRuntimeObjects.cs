#nullable enable

using WildsEngine.Core.Abstractions;
using WildsEngine.Core.Components;
using WildsEngine.Core.Contexts;
using WildsEngine.Core.Signals;
using WildsEngine.Core.States;

namespace FrontierPress.Processing
{
    /// <summary>
    /// Minimal consumer implementation of the existing Wilds component
    /// surface. No FrontierPress gameplay or domain semantics live here.
    /// </summary>
    internal sealed class FrontierWildsComponent :
        BaseComponent
    {
        private readonly FrontierWildsContext _context;
        private readonly FrontierWildsState _state;
        private readonly FrontierWildsSignal _signal;

        public FrontierWildsComponent(
            string layer)
            : base(layer)
        {
            _context =
                new FrontierWildsContext(
                    this,
                    $"{layer}.context");

            _state =
                new FrontierWildsState(
                    this,
                    _context,
                    $"{layer}.state");

            _signal =
                new FrontierWildsSignal(
                    this,
                    $"{layer}.signal");
        }

        public override IState State =>
            _state;

        public override ISignal Signal =>
            _signal;
    }

    internal sealed class FrontierWildsContext :
        WildsContext
    {
        public FrontierWildsContext(
            IComponent component,
            string layer)
            : base(
                component,
                layer)
        {
        }
    }

    internal sealed class FrontierWildsSignal :
        WildsSignal
    {
        public FrontierWildsSignal(
            IComponent component,
            string layer)
            : base(
                component,
                layer)
        {
        }
    }

    internal sealed class FrontierWildsState :
        WildsState
    {
        public FrontierWildsState(
            IComponent component,
            IContext context,
            string layer)
            : base(
                component,
                context,
                layer)
        {
        }

        public override bool Process(
            IStateInstruction instruction)
        {
            if (instruction == null)
            {
                return false;
            }

            return
                TryProcessNeighborInstruction(
                    instruction);
        }
    }
}
