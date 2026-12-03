// Name: Omnia ashraf ezz el-regal
// Student ID: 225106876

using System;
using System.Text;

namespace Cse111Task1;

public class StudentList
{
    public Student? First;
    public Student? Last;
    public int Count;

    // O(1): put the student at the front
    public void AddFront(int id)
    {
        Student node = new Student(id);
        node.Next = First;
        First = node;
        if (Last == null) Last = node;
        Count++;
    }

    // O(1): put the student at the end using Last
    public void AddEnd(int id)
    {
        Student node = new Student(id);
        if (Last == null)
        {
            First = node;
            Last = node;
        }
        else
        {
            Last.Next = node;
            Last = node;
        }
        Count++;
    }

    // O(n): drop the first match
    public bool Remove(int id)
    {
        Student? prev = null;
        Student? cur = First;

        while (cur != null && cur.Id != id)
        {
            prev = cur;
            cur = cur.Next;
        }

        if (cur == null) return false; // empty or missing

        if (prev == null) First = cur.Next; // removing the first
        else prev.Next = cur.Next;          // middle or last

        if (cur == Last) Last = prev;       // removed the last

        cur.Next = null;
        Count--;
        return true;
    }

    // O(n): turn the line around, no extra array
    public void Reverse()
    {
        Student? prev = null;
        Student? cur = First;
        Last = First;

        while (cur != null)
        {
            Student? next = cur.Next; // save Next before overwriting it
            cur.Next = prev;
            prev = cur;
            cur = next;
        }

        First = prev;
    }

    // O(n): write ids from first to last, separated by spaces
    public void Print()
    {
        StringBuilder sb = new StringBuilder();
        Student? cur = First;
        while (cur != null)
        {
            sb.Append(cur.Id);
            if (cur.Next != null) sb.Append(' ');
            cur = cur.Next;
        }
        Console.WriteLine(sb.ToString());
    }
}