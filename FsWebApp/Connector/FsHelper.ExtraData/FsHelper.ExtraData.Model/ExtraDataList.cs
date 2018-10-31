using System;
using System.Collections.Generic;

namespace FsHelper.ExtraData.Model
{
    [Serializable]
    public class ExtraDataList : List<ExtraDataFormat>
    {
        public ExtraDataList()
        {
        }

        public ExtraDataList(IEnumerable<ExtraDataFormat> data)
        {
            AddRange(data);
        }

        public ExtraDataList(params ExtraDataFormat[] data)
        {
            AddRange(data);
        }
    }
}