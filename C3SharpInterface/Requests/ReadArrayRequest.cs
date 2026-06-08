using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace C3SharpInterface.Requests
{
    public class ReadArrayRequest : Request
    {
        private List<string> _variables = new List<string>();   // stores the array in char values
        private ushort _startIdx;
        private ushort _endIdx;
        private string _varName;

        public string VariableName 
        { 
            get { return _varName; } 
        }

        public ushort StartIndex { get { return _startIdx; } }
        public ushort EndIndex { get { return _endIdx; } }

        public int Count { get { return _variables.Count; } }

        public ReadArrayRequest(string varName, ushort startIdx = 1, ushort endIdx = 255, ushort tag = 0)
        {
            if (startIdx < 1 || endIdx > 255 || startIdx > endIdx)
                throw new ArgumentException(
                    "Invalid start or end index. Start index must be >= 1, end index must be <= 255, and start index must be <= end index."
                    );

            Tag = tag;
            Type = Command.ReadMultiple;

            _varName = varName;
            _startIdx = startIdx;
            _endIdx = endIdx;
            Build();
        }

        private  void Build()
        {
            Reset();

            for (ushort i = _startIdx; i <= _endIdx; i++) 
            { 
                _variables.Add($"{_varName}[{i}]");
            }

            if (_variables.Count > 255)
            {
                _valid = false;
                return;
            }

            Append((byte)_variables.Count);

            foreach (string variable in _variables)
            {
                AppendWide(variable);
            }
        }

    }
}
