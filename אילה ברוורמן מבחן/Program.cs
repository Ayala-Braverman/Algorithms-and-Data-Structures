using System.Xml.Linq;


#region Question 1
int[] f1(int[] arr)
{
    int sum = arr[0], sumMax = arr[0], start = 0, end = 0, tempStart = 0;
    for (int i = 1; i < arr.Length; i++)
    {
        if (sum + arr[i] < arr[i])
        {
            sum = arr[i];
            tempStart = i;
        }
        else
        {
            sum += arr[i];
        }
        if (sum > sumMax)
        {
            sumMax = sum;
            start = tempStart;
            end = i;
        }
    }
    int[] result = new int[end - start + 1];
    for (int i = 0; i < result.Length; i++)
    {
        result[i] = arr[start + i];
    }
    return result;
}
#endregion

#region Question 3
Node f3(Node head)
{
    if (head == null)
        return null;
    Dictionary<Node, int> dp = new Dictionary<Node, int>();
    Dictionary<Node, Node> prev = new Dictionary<Node, Node>();
    Node current = head;
    int maxLen = 0;
    Node maxNode = null;
    while (current != null)
    {
        dp[current] = 1;
        prev[current] = null;
        Node temp = head;
        while (temp != current)
        {
            if (temp.Value <= current.Value && dp[temp] + 1 > dp[current])
            {
                dp[current] = dp[temp] + 1;
                prev[current] = temp;
            }
            temp = temp.Next;
        }
        if (dp[current] > maxLen)
        {
            maxLen = dp[current];
            maxNode = current;
        }
        current = current.Next;
    }
    Node newHead = null;
    while (maxNode != null)
    {
        Node newNode = new Node(maxNode.Value);
        newNode.Next = newHead;
        newHead = newNode;
        maxNode = prev[maxNode];
    }
    return newHead;
}


#endregion

#region Question 4
int f4(int[] arr, int x)
{
    Dictionary<int, int> pCount = new Dictionary<int, int>();
    pCount[0] = 1;
    int sum = 0, count = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        sum += arr[i];

        if (pCount.ContainsKey(sum - x))
            count += pCount[sum - x];

        if (!pCount.ContainsKey(sum))
            pCount[sum] = 0;

        pCount[sum]++;
    }
    return count;
}
#endregion

#region Question 5
int f5(int n, int t, int s)
{
    if (t > s)
        return n - s + 1;
    return n - t + 1;
}
#endregion

#region Question 2
class Ex2
{
    private Dictionary<int, int> values = new Dictionary<int, int>();
    private Dictionary<int, int> keyVersion = new Dictionary<int, int>();
    private int globalValue;
    private int globalVersion;
    public Ex2()
    {
        globalVersion = 0;
    }
    public void Set(int key, int val)
    {
        values[key] = val;
        keyVersion[key] = globalVersion;
    }
    public int Get(int key)
    {
        if (!values.ContainsKey(key))
            return globalValue;

        if (keyVersion[key] == globalVersion)
            return values[key];

        return globalValue;
    }
    public void SetAll(int val)
    {
        globalVersion++;
        globalValue = val;
    }
}

#endregion

#region class Node
class Node
{
    public int Value;
    public Node Next;

    public Node(int value)
    {
        Value = value;
        Next = null;
    }
}

#endregion

