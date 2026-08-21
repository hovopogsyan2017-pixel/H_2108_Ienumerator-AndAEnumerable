using System.Collections;

namespace EnumeratorAndEnumerable;

internal class CustomEnumerator : IEnumerator
{
    private Student[] _student;
    private int _index = -1;

    public CustomEnumerator(Student[] student)
    {
        _student = new Student[student.Length];
        for (int i = 0; i < _student.Length; i++)
            _student[i] = student[i];
    }

    public object Current
    {
        get
        {
            if (_index == -1)
                throw new InvalidOperationException();
            if (_index >= _student.Length)
                throw new ArgumentOutOfRangeException();
            return _student[_index];
        }
    }

    public bool MoveNext()
    {
        while (_index < _student.Length - 1)
        {
            _index++;
            if (_student[_index].Unit >= 18)
            {
                return true;
            }
        }
        return false;
    }





    public void Reset()
    {
        _index = -1;
    }
}

