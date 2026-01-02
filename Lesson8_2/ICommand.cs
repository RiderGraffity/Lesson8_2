using System;
using System.Collections.Generic;

namespace Lesson8_2
{
    internal interface ICommand<T>
    {
        void Execute(List<T> saveList);
        void Undo(List<T> returnList);
    }
}
