// Program.cs — Red de buses: menos transbordos (BFS)
using System;
using System.Collections.Generic;
using System.Diagnostics;

class Graph {
    // Mapas para nombres ↔ índices
    private readonly Dictionary<string,int> idx = new();
    private readonly List<string> rev = new();
    private readonly List<List<int>> adj = new();

    private int GetId(string name){
        if (!idx.TryGetValue(name, out int id)){
            id = rev.Count; idx[name]=id; rev.Add(name); adj.Add(new List<int>());
        }
        return id;
    }
    public void AddUndirected(string a, string b){
        int u = GetId(a), v = GetId(b);
        adj[u].Add(v); adj[v].Add(u);
    }
    public IEnumerable<string> Names => rev;

    public (List<string> path, int hops) BfsPath(string start, string goal){
        if(!idx.ContainsKey(start) || !idx.ContainsKey(goal)) return (new List<string>(), -1);
        int n = adj.Count; var visited = new bool[n]; var prev = new int[n];
        Array.Fill(prev, -1);
        var q = new Queue<int>(); int s = idx[start], t = idx[goal];
        visited[s] = true; q.Enqueue(s);

        while(q.Count>0){
            int u = q.Dequeue();
            if(u==t) break;
            foreach(var v in adj[u]){
                if(!visited[v]){
                    visited[v]=true; prev[v]=u; q.Enqueue(v);
                }
            }
        }
        if(!visited[t]) return (new List<string>(), -1);
        var route = new List<string>(); int cur=t;
        while(cur!=-1){ route.Add(rev[cur]); cur=prev[cur]; }
        route.Reverse();
        return (route, route.Count-1); // aristas = saltos = transbordos
    }

    public void PrintAllEdges(){
        for(int u=0; u<adj.Count; u++)
            foreach(var v in adj[u])
                if (u < v) // evitar duplicar arista no dirigida
                    Console.WriteLine($"{rev[u]} ↔ {rev[v]}");
    }
}

class App {
    static Graph LoadSample(){
        var g = new Graph();
        g.AddUndirected("Terminal","Parque");
        g.AddUndirected("Terminal","Universidad");
        g.AddUndirected("Universidad","Estadio");
        g.AddUndirected("Parque","Catedral");
        g.AddUndirected("Catedral","Estadio");
        g.AddUndirected("Estadio","Hospital");
        return g;
    }

    static void Main(){
        var g = LoadSample();
        while(true){
            Console.WriteLine("1) Ver paradas y conexiones  2) Menos transbordos A->B  3) Salir");
            Console.Write("> ");
            var op = Console.ReadLine();
            if(op=="1"){
                g.PrintAllEdges();
            } else if(op=="2"){
                Console.Write("Origen: ");  var a = Console.ReadLine()?.Trim();
                Console.Write("Destino: "); var b = Console.ReadLine()?.Trim();
                var sw = Stopwatch.StartNew();
                var (path, hops) = g.BfsPath(a!, b!);
                sw.Stop();
                if(hops<0) Console.WriteLine("No existe un trayecto.");
                else {
                    Console.WriteLine($"Trayecto: {string.Join(" -> ", path)}");
                    Console.WriteLine($"Transbordos: {hops}  |  Tiempo: {sw.ElapsedMilliseconds} ms");
                }
            } else break;
        }
    }
}
