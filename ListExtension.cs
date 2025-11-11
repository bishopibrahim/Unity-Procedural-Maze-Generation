using System.Collections;
using System.Collections.Generic;
using UnityEngine;

static class ListExtension
{

    public static T Pop<T>(this List<T> list, int index)
    {
        T r = list[index];
        list.RemoveAt(index);
        return r;
    }

    public static void DurstenfeldShuffle<T>(this List<T> list)
    {
        System.Random Rand = new System.Random();
        int length = list.Count;
        for (int i=length; i>0; i--)
        {   
            int RandomChoice = Rand.Next(0, i+1);

            if (RandomChoice != (i - 1))
            {
                T element = list[RandomChoice];
                list[RandomChoice] = list[i-1];
                list[i-1] = element;
            }
        }
    }
}