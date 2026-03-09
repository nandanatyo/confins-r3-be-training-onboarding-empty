using AdIns.DataModel.Base;
using Aliyun.Acs.Kms.Model.V20160120;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response
{
    public class ResRoomObj : BaseResponseObj
    {
        public long RoomID { get; set; }
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public long RoomTypeId { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
        public string RoomTypeName { get; set; }
        public string RoomTypeCode { get; set; }
        public bool IsActive { get; set; }
    }
}
