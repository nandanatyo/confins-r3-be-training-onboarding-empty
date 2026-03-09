<<<<<<< Updated upstream:AdIns.Template.Interface/TransactionService/IRefAddrTrService.cs
﻿using AdIns.Template.DTO.Request.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
=======
﻿using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
>>>>>>> Stashed changes:AdIns.Template.Interface/TransactionService/IRoomTrService.cs
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefAddrTrService
    {
<<<<<<< Updated upstream:AdIns.Template.Interface/TransactionService/IRefAddrTrService.cs
        Task AddRefAddr(ReqAddrRefAddObj request);
=======
        Task AddAndEditRoom(ReqAddAndEditRoomObj req);
        Task DeleteRoom(ReqByNameObj req);
>>>>>>> Stashed changes:AdIns.Template.Interface/TransactionService/IRoomTrService.cs
    }
}