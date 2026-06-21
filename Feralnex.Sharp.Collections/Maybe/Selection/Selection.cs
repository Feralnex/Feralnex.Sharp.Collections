using CommunityToolkit.HighPerformance;
using Feralnex.Sharp.Collections.Extensions;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Feralnex.Sharp.Collections
{
    public abstract partial class Selection<TTarget> : Maybe<TTarget>
    {
        private Many _many;
        private Maybe<TTarget> _current;

        protected volatile int _ticket;
        protected volatile int _serving;

        public override bool HasSome => _current.HasSome;
        public override int Count => _current.Count;

        public Selection()
        {
            _many = new Many();
            _current = None;
        }

        public Selection(TTarget target)
        {
            _many = new Many();

            bool isValid = Validate(target);

            if (isValid)
            {
                _many.Targets.Add(target);
                _current = _many;
            }
            else
                _current = None;
        }

        public Selection(Span<TTarget> targets)
        {
            _many = Initialize(targets, targets.Length);
            _current = _many.HasSome
                ? _many
                : None;
        }

        public Selection(List<TTarget> targets)
        {
            _many = Initialize(targets.GetItems(), targets.Count);
            _current = _many.HasSome
                ? _many
                : None;
        }

        public bool TryGetAt(int index, out TTarget? target)
        {
            bool isIndexValid = false;

            while (true)
            {
                int currentTicket = _ticket;
                int serving = _serving;
                int diff = serving - currentTicket;

                if (diff == 0)
                {
                    if (Interlocked.CompareExchange(ref _ticket, currentTicket + 1, currentTicket) == currentTicket)
                    {
                        isIndexValid = _many.TryGetAt(index, out target);

                        _serving++;

                        break;
                    }
                }
            }

            return isIndexValid;
        }

        public void Clear()
        {
            while (true)
            {
                int currentTicket = _ticket;
                int serving = _serving;
                int diff = serving - currentTicket;

                if (diff == 0)
                {
                    if (Interlocked.CompareExchange(ref _ticket, currentTicket + 1, currentTicket) == currentTicket)
                    {
                        if (HasSome)
                        {
                            _many.Targets.Clear();
                            _current = None;
                        }

                        _serving++;

                        break;
                    }
                }
            }
        }

        public void Add(TTarget target)
        {
            while (true)
            {
                int currentTicket = _ticket;
                int serving = _serving;
                int diff = serving - currentTicket;

                if (diff == 0)
                {
                    if (Interlocked.CompareExchange(ref _ticket, currentTicket + 1, currentTicket) == currentTicket)
                    {
                        bool hadSome = HasSome;
                        bool isValid = Validate(target);

                        if (isValid)
                        {
                            _many.Targets.Add(target);

                            if (!hadSome)
                                _current = _many;
                        }

                        _serving++;

                        break;
                    }
                }
            }
        }

        public void Add(TTarget[] targets)
            => Add(targets, targets.Length);

        public void Add(List<TTarget> targets)
            => Add(targets.GetItems(), targets.Count);

        public void Remove(TTarget target)
            => _current.IfSome(OnSomeRemove, target);

        public void Remove(TTarget[] targets)
            => Remove(targets, targets.Length);

        public void Remove(List<TTarget> targets)
            => Remove(targets.GetItems(), targets.Count);

        public override bool IfNone(Action none)
            => _current.IfNone(none);

        public override bool IfNone<TInput>(Action<TInput> none, TInput input)
            => _current.IfNone(none, input);

        public override bool IfNone<TOutput>(Func<TOutput> none, out TOutput output)
            => _current.IfNone(none, out output);

        public override bool IfNone<TInput, TOutput>(Func<TInput, TOutput> none, TInput input, out TOutput output)
            => _current.IfNone(none, input, out output);

        public override bool IfSome(Action some)
            => _current.IfSome(some);

        public override bool IfSome<TInput>(Action<TInput> some, TInput input)
            => _current.IfSome(some, input);

        public override bool IfSome(Action<TTarget> some)
            => _current.IfSome(some);

        public override bool IfSome<TInput>(Action<TTarget, TInput> some, TInput input)
            => _current.IfSome(some, input);

        public override bool IfSome<TOutput>(Func<TOutput> some, out TOutput output)
            => _current.IfSome(some, out output);

        public override bool IfSome<TInput, TOutput>(Func<TInput, TOutput> some, TInput input, out TOutput output)
            => _current.IfSome(some, input, out output);

        public override void Match(Action some, Action none)
            => _current.Match(some, none);

        public override void Match<TInput>(Action<TInput> some, Action<TInput> none, TInput input)
            => _current.Match(some, none, input);

        public override void Match(Action<TTarget> some, Action none)
            => _current.Match(some, none);

        public override void Match<TInput>(Action<TTarget, TInput> some, Action<TInput> none, TInput input)
            => _current.Match(some, none, input);

        public override TOutput Match<TOutput>(Func<TOutput> some, Func<TOutput> none)
            => _current.Match(some, none);

        public override TOutput Match<TInput, TOutput>(Func<TInput, TOutput> some, Func<TInput, TOutput> none, TInput input)
            => _current.Match(some, none, input);

        protected abstract bool Validate(TTarget target);

        protected abstract bool TryGetFirstTargetIndex(Span<TTarget> source, int length, out int firstTargetIndex);

        protected abstract int CountTargets(Span<TTarget> source, int startIndex, int length);

        protected abstract void FillTargets(Span<TTarget> source, int startIndex, Span<TTarget> destination, int destinationIndex, int length);

        private Many Initialize(Span<TTarget> targets, int length)
        {
            int firstTargetIndex = 0;
            bool mightHaveSome = length > 0
                && TryGetFirstTargetIndex(targets, length, out firstTargetIndex);
            int count = mightHaveSome
                ? CountTargets(targets, firstTargetIndex + 1, length) + 1
                : 0;

            if (count > 1)
            {
                List<TTarget> nonEmptyTargets = new List<TTarget>(count);
                TTarget[] items = nonEmptyTargets.GetItems();
                int version = nonEmptyTargets.GetVersion();

                items.DangerousGetReferenceAt(0) = targets.DangerousGetReferenceAt(firstTargetIndex);
                FillTargets(targets, firstTargetIndex + 1, items, 1, length);

                nonEmptyTargets.SetCount(count);
                nonEmptyTargets.SetVersion(++version);

                return new Many(nonEmptyTargets);
            }
            else if (count == 1)
            {
                return new Many(targets.DangerousGetReferenceAt(firstTargetIndex));
            }
            else
            {
                return new Many();
            }
        }

        private void Add(Span<TTarget> targets, int length)
        {
            while (true)
            {
                int currentTicket = _ticket;
                int serving = _serving;
                int diff = serving - currentTicket;

                if (diff == 0)
                {
                    if (Interlocked.CompareExchange(ref _ticket, currentTicket + 1, currentTicket) == currentTicket)
                    {
                        bool hadSome = HasSome;
                        int firstTargetIndex = 0;
                        bool mightHaveSome = length > 0
                            && TryGetFirstTargetIndex(targets, length, out firstTargetIndex);
                        int count = mightHaveSome
                            ? CountTargets(targets, firstTargetIndex + 1, length) + 1
                            : 0;

                        if (count > 0)
                        {
                            int newCapacity = _many.Count + count;

                            _many.Targets.EnsureCapacity(newCapacity);

                            TTarget[] items = _many.Targets.GetItems();
                            int version = _many.Targets.GetVersion();

                            items.DangerousGetReferenceAt(_many.Targets.Count) = targets.DangerousGetReferenceAt(firstTargetIndex);
                            FillTargets(targets, firstTargetIndex + 1, items, _many.Targets.Count + 1, length);

                            _many.Targets.SetCount(newCapacity);
                            _many.Targets.SetVersion(++version);

                            if (!hadSome)
                                _current = _many;
                        }

                        _serving++;

                        break;
                    }
                }
            }
        }

        private void Remove(Span<TTarget> targets, int length)
        {
            while (true)
            {
                int currentTicket = _ticket;
                int serving = _serving;
                int diff = serving - currentTicket;

                if (diff == 0)
                {
                    if (Interlocked.CompareExchange(ref _ticket, currentTicket + 1, currentTicket) == currentTicket)
                    {
                        int firstTargetIndex = 0;
                        bool mightHaveSome = length > 0
                            && TryGetFirstTargetIndex(targets, length, out firstTargetIndex);
                        int count = mightHaveSome
                            ? CountTargets(targets, firstTargetIndex + 1, length) + 1
                            : 0;

                        if (count > 0)
                        {
                            Span<TTarget> span = targets.Slice(firstTargetIndex, length - firstTargetIndex);

                            for (int index = 0; index < span.Length; index++)
                                _many.Targets.Remove(span.DangerousGetReferenceAt(index));

                            if (_many.Count == 0)
                                _current = None;
                        }

                        _serving++;

                        break;
                    }
                }
            }
        }

        private void OnSomeRemove(TTarget target)
        {
            while (true)
            {
                int currentTicket = _ticket;
                int serving = _serving;
                int diff = serving - currentTicket;

                if (diff == 0)
                {
                    if (Interlocked.CompareExchange(ref _ticket, currentTicket + 1, currentTicket) == currentTicket)
                    {
                        bool isValid = Validate(target);

                        if (isValid)
                        {
                            bool removed = _many.Targets.Remove(target);

                            if (removed && _many.Count == 0)
                                _current = None;
                        }

                        _serving++;

                        break;
                    }
                }
            }
        }
    }
}
