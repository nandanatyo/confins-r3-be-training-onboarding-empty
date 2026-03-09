using AdIns.DataModel.Base;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RoomType

{

    public class ResRoomTypeObj : BaseResponseObj

    {

        public long RoomTypeId { get; set; }

        public string RoomTypeCode { get; set; }

        public string RoomTypeName { get; set; }

        public bool IsActive { get; set; }

    }

}

