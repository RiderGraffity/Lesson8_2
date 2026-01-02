using System;
using System.Collections.Generic;

namespace Lesson8_2
{
    internal class MyCollection<T> : ICommand<T>
    {
        public List<T> Collection { get; set; }

        public void Execute(List<T> saveList)
        {
            Collection = new List<T>(saveList);
        }

        public void Undo(List<T> returnList)
        {
            returnList.Clear();
            returnList.AddRange(Collection);
        }
    }
}
