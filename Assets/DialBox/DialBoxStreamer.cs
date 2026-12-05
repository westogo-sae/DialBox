using System;
using System.Collections.Generic;
using UnityEngine;
using Westhouse.DialBox;

public class DialBoxStreamer
{  
    private DialBox loadedDial;
    private DialNode currentNode;
    private List<DialNode> routeHistory;
    public DialBoxStreamer(DialBox dialBox)
    {
        loadedDial = dialBox;
        currentNode = loadedDial.vNodes[0].dialNode; // node[0] is assumed as Start
        routeHistory = new();
    }

    /// <summary>
    /// Load the Next Dialogue Node in Dialogue Tree
    /// </summary>
    /// <param name="route">The node option to traverse to is there are multiple</param>
    /// <returns>null if end of branch</returns>
    public DialNode Next(int route = 0)
    {
        do 
        { 
            if(NextRaw() == null) return null; 
        }
        while(currentNode.buffer);

        return currentNode;
    }

    /// <summary>
    /// Same functionality as Next, but includes buffers
    /// </summary>
    public DialNode NextRaw(int route = 0)
    {
        List<DialNode> nextNodes = currentNode.NodeOutRefsRaw;

        route = Math.Clamp(route, 0, nextNodes.Count - 1);

        routeHistory.Add(currentNode); // remember last node
        currentNode = nextNodes[route];
        return currentNode;
    }

     /// <summary>
    /// Load the Previous Dialogue Entered Prior to the current
    /// </summary>
    /// <returns>null if start of tree</returns>
    public DialNode Previous()
    {
        do { PreviousRaw(); }  while(currentNode.buffer);
        return currentNode;
    }

    /// <summary>
    /// Same functionality as Reverse, but includes buffers
    /// </summary>
    public DialNode PreviousRaw()
    {
        int lastNodeIndex = routeHistory.Count - 1;
        if(lastNodeIndex < 0) return null; // exit if at start

        currentNode = routeHistory[lastNodeIndex];
        routeHistory.RemoveAt(lastNodeIndex);
        return currentNode;
    }
}
