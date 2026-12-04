public class MedianFinder {
    private PriorityQueue<int, int> MinHeap {get;set;}
    private PriorityQueue<int, int> MaxHeap {get;set;}
    public MedianFinder() {
        this.MinHeap = new PriorityQueue<int,int>();
        this.MaxHeap = new PriorityQueue<int,int>(Comparer<int>.Create((a,b)=>b.CompareTo(a)));
    }
    
    public void AddNum(int num) {
        MaxHeap.Enqueue(num,num);

        if(MaxHeap.Count > 0 && MinHeap.Count > 0 && MaxHeap.Peek() > MinHeap.Peek())
        {
            var val = MaxHeap.Dequeue();
            this.MinHeap.Enqueue(val,val);
        }

        //Arrage size
        if(MaxHeap.Count > MinHeap.Count + 1)
        {
            var val = MaxHeap.Dequeue();
            MinHeap.Enqueue(val,val);
        }else if (MinHeap.Count > MaxHeap.Count)
        {
            var val = MinHeap.Dequeue();
            MaxHeap.Enqueue(val,val);
        }
    }
    
    public double FindMedian() {
        if(MaxHeap.Count > MinHeap.Count) return MaxHeap.Peek(); 
        return (MaxHeap.Peek() + MinHeap.Peek()) / 2.0;
    }
}