using AdIns.Template.DTO.Response.FamilyRelation;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefFamilyRelationTrObService
    {
        Task<ResFamilyRelationListObj> GetAllFamilyRelation();
    }
}