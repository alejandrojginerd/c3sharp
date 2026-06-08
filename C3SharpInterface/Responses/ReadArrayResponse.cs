using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace C3SharpInterface.Responses
{
    public class ReadArrayResponse : Response
    {
        private List<string> _values = new List<string>();
        private List<Error> _errors = new List<Error>();
        //private string _varName = string.Empty;

        public int Count { get { return _values.Count; } }

        public string this[int index] { get { return _values[index]; } }

        public Error Error(int index)
        {
            return _errors[index];
        }

        public bool IsWritten
        {
            get { return (Type == Command.WriteMultiple); }
        }

        protected override void ParseInternal()
        {
            _values.Clear();
            _errors.Clear();

            byte count = 0;

            Extract(out count);

            if (Valid)
            {
                byte code;
                string value;

                for (int i = 0; i < (int)count; ++i)
                {
                    Extract(out code);
                    ExtractWide(out value);

                    _values.Add(JsonConvert.DeserializeObject<string> (value));
                    _errors.Add((Error)code);
                }
            }
            //var match = Regex.Match(_values[0], @"(\w+)\[");
            //_varName = match.Groups[1].Value;
        }

        public string[] Values
        {
           get{ return _values.ToArray(); }
        }
    }
}
