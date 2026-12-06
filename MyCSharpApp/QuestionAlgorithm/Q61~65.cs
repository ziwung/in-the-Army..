using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
class Q61_65{
    private static StreamReader sr = new StreamReader(new BufferedStream(Console.OpenStandardInput()));
    private static StreamWriter sw = new StreamWriter(new BufferedStream(Console.OpenStandardOutput()));
    private static  string[] line = new string[0];
    private static int lineIdx = 0;
    private static string NextToken(){
        while(lineIdx >= line.Length){
            string s = sr.ReadLine()!;
            if(s == null) return null!;
            line = s.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            lineIdx = 0;
        }
        return line[lineIdx++];
    }
    private static int NextInt() => int.Parse(NextToken())!;
    private static long NextLong() => long.Parse(NextToken()!);
    static void Main()
    {
        // // A61 B61
        // int N = NextInt();
        // int M = NextInt();
        // List<int>[] Node = new List<int>[N+1];
        // for(int i = 0; i<=N; i++) Node[i] = new List<int>();
        // for(int i = 0; i<M; i++)
        // {
        //     int first = NextInt();
        //     int secound = NextInt();
        //     Node[first].Add(secound);
        //     Node[secound].Add(first);
        // } 
        // int max = -100;
        // for(int i = 0; i<=N; i++)
        // {
        //     max = Math.Max(max,Node[i].Count());
        // }

        // // A62
        // int N = NextInt();
        // int M = NextInt();
        // List<int>[] Node = new List<int>[N+1];
        // for(int i = 0; i<=N; i++) Node[i] = new List<int>();
        // for(int i = 0; i<M; i++)
        // {
        //     int first = NextInt();
        //     int secound = NextInt();
        //     Node[first].Add(secound);
        //     Node[secound].Add(first);
        // } 
        // Stack<int> stack = new Stack<int>();
        // bool[] bnode = new bool[N+1];
        // bnode[0] = true;
        // stack.Push(1); // 0번노드는 없음
        // bnode[1] = true;
        // int now = 1;
        // while(stack.Count() > 0)
        // {
        //     int i = 0;
        //     while(Node[now].Count()>i&&bnode[Node[now][i]])
        //     {
        //         i++;
        //     }
        //     if (Node[now].Count() <= i)
        //     {
        //         now = stack.Pop();
        //     }
        //     else
        //     {
        //         int a = Node[now][i];
        //         stack.Push(a);
        //         bnode[a] = true;
        //         now = a;
        //     }
        // }
        // int ak = 0;
        // for(int i = 0; i<N+1; i++)
        // {
        //     if(!bnode[i]) ak = 1;
        // }
        // if(ak == 1) Console.WriteLine("안연결");
        // else Console.WriteLine("연결");

        // // B62
        // int N = NextInt();
        // int M = NextInt();
        // List<int>[] Node = new List<int>[N+1];
        // for(int i = 0; i<=N; i++) Node[i] = new List<int>();
        // for(int i = 0; i<M; i++)
        // {
        //     int first = NextInt();
        //     int secound = NextInt();
        //     Node[first].Add(secound);
        //     Node[secound].Add(first);
        // } 
        //         Stack<int> stack = new Stack<int>();
        // bool[] bnode = new bool[N+1];
        // bnode[0] = true;
        // stack.Push(1); // 0번노드는 없음
        // bnode[1] = true;
        // int now = 1;
        // while(now != N)
        // {
        //     int i = 0;
        //     while(Node[now].Count()>i&&bnode[Node[now][i]])
        //     {
        //         i++;
        //     }
        //     if (Node[now].Count() <= i)
        //     {
        //         stack.Pop();
        //         now = stack.Peek();
        //     }
        //     else
        //     {
        //         int a = Node[now][i];
        //         stack.Push(a);
        //         bnode[a] = true;
        //         now = a;
        //     }
        // }
        // int count = stack.Count();
        // for(int i = 0; i<count; i++){
        //     Console.WriteLine(stack.Pop());
        // }

        // //A63
        // int N = NextInt();
        // int M = NextInt();
        // List<int>[] Node = new List<int>[N + 1];
        // for (int i = 0; i <= N; i++) Node[i] = new List<int>();

        // for (int i = 0; i < M; i++)
        // {
        //     int first = NextInt();
        //     int second = NextInt();
        //     Node[first].Add(second);
        //     Node[second].Add(first);
        // }

        // int[] dp = new int[N + 1];
        // bool[] visited = new bool[N + 1];
        // Array.Fill(dp, -1); // 도달할 수 없는 노드는 -1로 표시 (필요시 0이나 큰 값으로 변경)

        // Queue<int> q = new Queue<int>();
        // q.Enqueue(1);
        // visited[1] = true;
        // dp[1] = 0;

        // int distance = 0;

        // while (q.Count > 0)
        // {
        //     int levelSize = q.Count;  // distance늘리는 반복 (+ for문 얼마나 돌릴지 정함)
        //     distance++;

        //     for (int i = 0; i < levelSize; i++)
        //     {
        //         int now = q.Dequeue();

        //         foreach (int next in Node[now])
        //         {
        //             if (!visited[next])
        //             {
        //                 visited[next] = true;
        //                 dp[next] = distance;
        //                 q.Enqueue(next);
        //             }
        //         }
        //     }
        // }
        // for(int i = 1; i<=N; i++)
        // {
        //     Console.WriteLine(dp[i]);
        // }

        // // A64&B64
        // int N = NextInt();
        // int M = NextInt();
        // List<(int to,int weight)>[] Node = new List<(int to,int weight)>[N + 1];
        // for (int i = 0; i <= N; i++) Node[i] = new List<(int to ,int weight)>();
        // for (int i = 0; i < M; i++)
        // {
        //     int first = NextInt();
        //     int second = NextInt();
        //     int third = NextInt();
        //     Node[first].Add((second,third));
        //     Node[second].Add((first,third));
        // }
        // PriorityQueue<int,int> pq = new PriorityQueue<int,int>();
        // int[] minlen = new int[N+1];
        // for(int i = 0; i<N+1; i++) minlen[i] = 1000; minlen[1] = 0;
        // pq.Enqueue(1,0);
        // int nowdis = 0;
        // int now = 0;
        // int[] s = new int[N+1]; s[1] = 1;
        // while(now != N)
        // {
        //     now = pq.Dequeue();
        //     nowdis = minlen[now];
        //     for(int i = 0; i<Node[now].Count(); i++)
        //     {
        //         var edge = Node[now][i];
        //         int nextNode = edge.to;
        //         int cost = edge.weight;
        //         if(minlen[nextNode]> nowdis+cost)
        //         {
        //             pq.Enqueue(nextNode, nowdis + cost);
        //             minlen[nextNode] = nowdis + cost;
        //             s[nextNode] = s[now]*10 + nextNode;
        //         }
        //     } 
        // }
        // foreach(int a in minlen)
        // {
        //     Console.WriteLine(a);
        // }
        // Console.WriteLine(s[N]);

        // // A65
        // int N = NextInt();
        // List<int>[] Node = new List<int>[N + 1];
        // for (int i = 0; i <= N; i++) Node[i] = new List<int>();
        // for (int i = 2; i < N+1; i++)
        // {
        //     Node[i].Add(NextInt());
        // }
        // int[] array = new int[N+1];
        // for(int i = N; i>1; i--)
        // {
        //     array[Node[i][0]] += array[i]+1;
        // }
        // foreach(int i in array)
        // {
        //     Console.Write(i+" ");
        // }

        // B65
        int N = NextInt();
        int M = N-1;
        List<int>[] Node = new List<int>[N + 1];
        for (int i = 0; i <= N; i++) Node[i] = new List<int>();
        for (int i = 0; i < M; i++)
        {
            int first = NextInt();
            int second = NextInt();
            Node[first].Add((second));
            Node[second].Add((first));
        }
        int[] rank = new int[N+1];
        int T = NextInt();
        bool[] bnode = new bool[N+1];
        DFS2(Node,bnode, T, rank, 0);
        for(int i = 1; i <= N; i++) Console.WriteLine($"{i}번 사원의 랭크는{rank[i]}");
    }
    public static void DFS(List<int>[] Node,bool[] bnode, int n)
    {
        bnode[n] = true;
        for(int i = 0; i<Node[n].Count; i++)
        {
            int nex = Node[n][i];
            if(!bnode[nex]) DFS(Node,bnode,nex); 
        }
    }
    public static void DFS2(List<int>[] Node,bool[] bnode, int n, int[] rank,int nowcount)
    {
        bnode[n] = true;
        nowcount += 1;
        for(int i = 0; i<Node[n].Count; i++)
        {
            int nex = Node[n][i];
            if(!bnode[nex]) {
                DFS2(Node,bnode,nex,rank,nowcount);
            } 
        }
        nowcount -= 1;
        rank[n] = nowcount;
    }
}
