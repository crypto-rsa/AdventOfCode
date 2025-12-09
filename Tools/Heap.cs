using System.Collections.Generic;

namespace Tools
{
    internal readonly struct HeapItem<TElement, TValue>
        where TValue : System.Numerics.INumber<TValue>
    {
        public HeapItem(TElement element, TValue value)
        {
            Element = element;
            Value = value;
        }

        public TElement Element { get; }

        public TValue Value { get; }
    }

    internal abstract class HeapBase<TElement, TValue>
        where TValue : System.Numerics.INumber<TValue>
    {
        private readonly List<HeapItem<TElement, TValue>> _list = new() { default };

        protected HeapBase(TValue maxValue)
        {
            MaxValue = maxValue;
        }

        protected TValue MaxValue { get; }

        public int Count => _list.Count - 1;

        public void Push(TElement element, TValue value)
        {
            _list.Add(new HeapItem<TElement, TValue>(element, value));
            SiftUp(_list.Count - 1);
        }

        public TElement Pop()
        {
            TElement result = _list[1].Element;
            _list[1] = _list[^1];
            _list.RemoveAt(_list.Count - 1);
            SiftDown(1);

            return result;
        }

        private static int Parent(int i) => i / 2;
        private static int Left(int i) => i * 2;
        private static int Right(int i) => i * 2 + 1;

        private void SiftUp(int index)
        {
            int current = index;

            while (current > 1)
            {
                int parent = Parent(current);

                if (_list[current].Value > _list[parent].Value)
                    return;

                (_list[parent], _list[current]) = (_list[current], _list[parent]);
                current = parent;
            }
        }

        private void SiftDown(int index)
        {
            int current = index;

            while (current < _list.Count)
            {
                int smallest = GetSmallest(current);

                if (smallest == current)
                    return;

                (_list[current], _list[smallest]) = (_list[smallest], _list[current]);
                current = smallest;
            }

            int GetSmallest(int root)
            {
                int left = Left(root);
                int right = Right(root);

                if (GetSmaller(root, left) == root && GetSmaller(root, right) == root)
                    return root;

                return GetSmaller(left, right);
            }

            int GetSmaller(int i, int j)
            {
                TValue iValue = i < _list.Count ? _list[i].Value : MaxValue;
                TValue jValue = j < _list.Count ? _list[j].Value : MaxValue;

                return iValue <= jValue ? i : j;
            }
        }
    }

    internal class Heap<TElement>() : HeapBase<TElement, int>(int.MaxValue);

    internal class LongHeap<TElement>() : HeapBase<TElement, long>(long.MaxValue);
}
