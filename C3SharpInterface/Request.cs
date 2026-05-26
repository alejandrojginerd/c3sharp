/*
 * Copyright (c) 2020-2022 Dmitry Lavygin <vdm.inbox@gmail.com>
 * S.P. Kapitsa Research Institute of Technology of Ulyanovsk State University.
 * All rights reserved.
 *
 * Redistribution and use in source and binary forms, with or without
 * modification, are permitted provided that the following conditions are met:
 *     1. Redistributions of source code must retain the above copyright
 *        notice, this list of conditions and the following disclaimer.
 *
 *     2. Redistributions in binary form must reproduce the above copyright
 *        notice, this list of conditions and the following disclaimer in the
 *        documentation and/or other materials provided with the distribution.
 *
 *     3. Neither the name of the copyright holder nor the names of its
 *        contributors may be used to endorse or promote products derived from
 *        this software without specific prior written permission.
 *
 * THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS 
 * "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT 
 * LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
 * A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
 * HOLDER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
 * SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
 * LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
 * DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
 * THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
 * (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
 * OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
 */
using C3SharpInterface.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace C3SharpInterface
{
    public class Request
    {
        protected int _readOffset = 0;

        protected void BeginParse()
        {
            _readOffset = 0;
        }

        protected int _offset = 0;
        protected bool _valid = true;

        public ushort Tag = 0;
        public Command Type = Command.Invalid;
        public byte[] Payload = new byte[65534];
        public bool Valid
        {
            get { return _valid && (Type != Command.Invalid); }
        }
        public int Size
        {
            get { return (_valid && _offset >= 0 && _offset <= Payload.Length) ? _offset : 0; }
            set
            {
                if (value < 0 || value > Payload.Length)
                {
                    _valid = false;
                    return;
                }
                _offset = value;
            }
        }
    
        public void Reset()
        {
            _offset = 0;
            _valid = true;
        }

        protected virtual void ParseInternal()
        {
        }

        public T As<T>() where T : Request, new()
        {
            if (!Valid)
                return null;

            T child = new T();

            // Copy the base state into the new instance
            child.Tag = Tag;
            child.Type = Type;
            child._valid = _valid;
            child.Size = Size;
            Array.Copy(Payload, child.Payload, _offset);

            child.ParseInternal();

            return child._valid ? child : null;
        }
        #region Read overloads for various data types
        public void Extract(out byte data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(byte) > _offset)
            {
                _valid = false;
                return;
            }

            data = Payload[_readOffset++];
        }

        public void Extract(byte[] data)
        {
            if (!_valid || _readOffset + data.Length > _offset)
            {
                _valid = false;
                return;
            }

            Array.Copy(Payload, _readOffset, data, 0, data.Length);
            _readOffset += data.Length;
        }

        public void Extract(out sbyte data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(sbyte) > _offset)
            {
                _valid = false;
                return;
            }

            data = (sbyte)Payload[_readOffset++];
        }

        public void Extract(out short data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(short) > _offset)
            {
                _valid = false;
                return;
            }

            data = (short)Payload[_readOffset++];
            data <<= 8;
            data |= (short)Payload[_readOffset++];
        }

        public void Extract(out ushort data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(ushort) > _offset)
            {
                _valid = false;
                return;
            }

            data = (ushort)Payload[_readOffset++];
            data <<= 8;
            data |= (ushort)Payload[_readOffset++];
        }

        public void Extract(out int data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(int) > _offset)
            {
                _valid = false;
                return;
            }

            data = (int)Payload[_readOffset++];
            data <<= 8;
            data |= (int)Payload[_readOffset++];
            data <<= 8;
            data |= (int)Payload[_readOffset++];
            data <<= 8;
            data |= (int)Payload[_readOffset++];
        }

        public void Extract(out uint data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(uint) > _offset)
            {
                _valid = false;
                return;
            }

            data = (uint)Payload[_readOffset++];
            data <<= 8;
            data |= (uint)Payload[_readOffset++];
            data <<= 8;
            data |= (uint)Payload[_readOffset++];
            data <<= 8;
            data |= (uint)Payload[_readOffset++];
        }

        public void Extract(out long data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(long) > _offset)
            {
                _valid = false;
                return;
            }

            data = (long)Payload[_readOffset++];
            data <<= 8;
            data |= (long)Payload[_readOffset++];
            data <<= 8;
            data |= (long)Payload[_readOffset++];
            data <<= 8;
            data |= (long)Payload[_readOffset++];
            data <<= 8;
            data |= (long)Payload[_readOffset++];
            data <<= 8;
            data |= (long)Payload[_readOffset++];
            data <<= 8;
            data |= (long)Payload[_readOffset++];
            data <<= 8;
            data |= (long)Payload[_readOffset++];
        }

        public void Extract(out ulong data)
        {
            data = 0;

            if (!_valid || _readOffset + sizeof(ulong) > _offset)
            {
                _valid = false;
                return;
            }

            data = (ulong)Payload[_readOffset++];
            data <<= 8;
            data |= (ulong)Payload[_readOffset++];
            data <<= 8;
            data |= (ulong)Payload[_readOffset++];
            data <<= 8;
            data |= (ulong)Payload[_readOffset++];
            data <<= 8;
            data |= (ulong)Payload[_readOffset++];
            data <<= 8;
            data |= (ulong)Payload[_readOffset++];
            data <<= 8;
            data |= (ulong)Payload[_readOffset++];
            data <<= 8;
            data |= (ulong)Payload[_readOffset++];
        }

        public void ExtractAscii(out string data)
        {
            data = "";
            ushort length;

            Extract(out length);

            if (!_valid || _readOffset + length > _offset)
            {
                _valid = false;
                return;
            }

            data = Encoding.ASCII.GetString(Payload, _readOffset, (int)length);
            _readOffset += (int)length;
        }

        public void ExtractWide(out string data)
        {
            data = "";
            ushort length;

            Extract(out length);

            length *= 2;

            if (!_valid || _readOffset + length > _offset)
            {
                _valid = false;
                return;
            }

            data = Encoding.Unicode.GetString(Payload, _readOffset, (int)length);
            _readOffset += (int)length;
        }
        #endregion


        #region Append overloads for various data types
        public void Append(bool value)
        {
            Append((byte) (value ? 1 : 0));
        }

        public void Append(byte[] data)
        {
            if (!_valid || _offset + data.Length > Payload.Length)
            {
                _valid = false;
                return;
            }

            Array.Copy(data, 0, Payload, _offset, data.Length);
            _offset += data.Length;
        }

        public void Append(byte[] data, int dataOffset, int dataSize)
        {
            if (!_valid || dataOffset < 0 || dataSize < 0 || _offset + dataSize > Payload.Length)
            {
                _valid = false;
                return;
            }

            Array.Copy(data, dataOffset, Payload, _offset, dataSize);
            _offset += dataSize;
        }

        public void Append(sbyte value)
        {
            if (!_valid || _offset + sizeof(sbyte) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = (byte) value;
        }

        public void Append(byte value)
        {
            if (!_valid || _offset + sizeof(byte) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = value;
        }

        public void Append(short value)
        {
            if (!_valid || _offset + sizeof(short) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = (byte) (value >> 8);
            Payload[_offset++] = (byte) (value & 0x00FF);
        }

        public void Append(ushort value)
        {
            if (!_valid || _offset + sizeof(ushort) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = (byte) (value >> 8);
            Payload[_offset++] = (byte) (value & 0x00FF);
        }

        public void Append(int value)
        {
            if (!_valid || _offset + sizeof(int) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = (byte) ((value >> 24) & 0x000000FF);
            Payload[_offset++] = (byte) ((value >> 16) & 0x000000FF);
            Payload[_offset++] = (byte) ((value >> 8) & 0x000000FF);
            Payload[_offset++] = (byte) (value & 0x000000FF);
        }

        public void Append(uint value)
        {
            if (!_valid || _offset + sizeof(uint) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = (byte) ((value >> 24) & 0x000000FFU);
            Payload[_offset++] = (byte) ((value >> 16) & 0x000000FFU);
            Payload[_offset++] = (byte) ((value >> 8) & 0x000000FFU);
            Payload[_offset++] = (byte) (value & 0x000000FFU);
        }

        public void Append(long value)
        {
            if (!_valid || _offset + sizeof(long) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = (byte) ((value >> 56) & 0x00000000000000FFL);
            Payload[_offset++] = (byte) ((value >> 48) & 0x00000000000000FFL);
            Payload[_offset++] = (byte) ((value >> 40) & 0x00000000000000FFL);
            Payload[_offset++] = (byte) ((value >> 32) & 0x00000000000000FFL);
            Payload[_offset++] = (byte) ((value >> 24) & 0x00000000000000FFL);
            Payload[_offset++] = (byte) ((value >> 16) & 0x00000000000000FFL);
            Payload[_offset++] = (byte) ((value >> 8) & 0x00000000000000FFL);
            Payload[_offset++] = (byte) (value & 0x00000000000000FFL);
        }

        public void Append(ulong value)
        {
            if (!_valid || _offset + sizeof(ulong) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[_offset++] = (byte) ((value >> 56) & 0x00000000000000FFUL);
            Payload[_offset++] = (byte) ((value >> 48) & 0x00000000000000FFUL);
            Payload[_offset++] = (byte) ((value >> 40) & 0x00000000000000FFUL);
            Payload[_offset++] = (byte) ((value >> 32) & 0x00000000000000FFUL);
            Payload[_offset++] = (byte) ((value >> 24) & 0x00000000000000FFUL);
            Payload[_offset++] = (byte) ((value >> 16) & 0x00000000000000FFUL);
            Payload[_offset++] = (byte) ((value >> 8) & 0x00000000000000FFUL);
            Payload[_offset++] = (byte) (value & 0x00000000000000FFUL);
        }

        public void AppendAscii(string data)
        {
            byte[] array = Encoding.ASCII.GetBytes(data);
            Append((ushort) array.Length);
            Append(array);
        }

        public void AppendWide(string data)
        {
            byte[] array = Encoding.Unicode.GetBytes(data);
            Append((ushort) data.Length);
            Append(array);
        }
        #endregion
        public void Set(int offset, uint value)
        {
            if (!_valid || offset < 0 || offset + sizeof(uint) > Payload.Length)
            {
                _valid = false;
                return;
            }
            Payload[offset++] = (byte) ((value >> 24) & 0x000000FF);
            Payload[offset++] = (byte) ((value >> 16) & 0x000000FF);
            Payload[offset++] = (byte) ((value >> 8) & 0x000000FF);
            Payload[offset++] = (byte) (value & 0x000000FF);
        }
    }
}
