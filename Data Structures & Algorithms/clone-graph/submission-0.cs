/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution {
    public Node CloneGraph(Node node) 
    {
        if (node == null)
            return null;

        Dictionary <Node, Node> o2n = new();
        Queue <Node> q = new();

        o2n [node] = new Node (node.val);
        q.Enqueue (node);

        while (q.Count > 0)
        {
            var curr = q.Dequeue();

            foreach (var n in curr.neighbors)
            {
                if (!o2n.ContainsKey (n))
                {
                    o2n[n] = new Node (n.val);
                    q.Enqueue (n);
                }
                o2n[curr].neighbors.Add (o2n[n]);
            }
        }

        return o2n[node];
    }
}
