using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Util;
using AdIns.Util.Extensions;
using AdIns.Util.HttpClientManager;
using AdIns.Util.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using NLog;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using AdIns.Util.Queue;
using Newtonsoft.Json;
using System.Text;
using AdIns.Util.RabbitMQ;
using AdIns.Prototype.DTO.Response.Journal;
using AdIns.Prototype.DTO.CustomObj.Journal;
using AdIns.Template.DTO.Request.General;

namespace AdIns.Prototype.BusinessService.Journal
{
    public class JournalTrService : BaseService
    {
        #region CONSTRUCTOR
        private readonly IConfiguration iConfiguration;
        private readonly IQueueService iQueueService;
        private readonly Logger rabbitMqLogger = LogManager.GetLogger("RabbitMqLog");

        public JournalTrService(IHttpContextAccessor ContextAccessor, IQueueService iQueueService, IConfiguration iConfiguration) : base(ContextAccessor)
        {
            this.iQueueService = iQueueService;
            this.iConfiguration = iConfiguration;
        }
        #endregion

        #region PRIVATE VARIABLE
        private const string TYPE_STRING = "System.String";
        private const string TYPE_DECIMAL = "System.Decimal";
        private const string TYPE_INT32 = "System.Int32";
        private const string TYPE_INT64 = "System.Int64";
        #endregion

        #region JOURNAL
        public async Task<ModelJournalObj> CreateJournalObj(ModelJournalObj modelJournalObj, DateTime businessDt, string journalNo = "")
        {
            #region INTI & PROCESS
            //DateTime jrMPostingDate = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Unspecified);
            DateTime jrMPostingDate = businessDt;

            ReqByCodeObj reqbyCodeObj = new()
            {
                Code = modelJournalObj.trxCode
            };
            ResJrMHeaderObj resJrMHeaderObj = await GetJrMHeaderByTrxTypeCode(reqbyCodeObj);
            JrMHeaderObj jrMHeader = new()
            {
                JrMHeaderId = resJrMHeaderObj.JrMHeaderId,
                SubSystem = resJrMHeaderObj.SubSystem,
                TrxTypeCode = resJrMHeaderObj.TrxTypeCode,
                TrxDesc = resJrMHeaderObj.TrxDesc
            };

            if (jrMHeader != null)
            {
                ReqByIdObj reqByIdObj = new()
                {
                    Id = jrMHeader.JrMHeaderId
                };

                #region "Get All Facts and Item Values Setting for each Group"
                ResListJrMGroupObj resListJrMGroupObj = await GetListJrMGroupByJrMHeaderId(reqByIdObj);
                #endregion

                JrMHeaderRObj newJrMHeaderR = await fillJrMHeaderR(modelJournalObj, jrMHeader, jrMPostingDate, resListJrMGroupObj.jrMGroups);
                Dictionary<string, object> DataObjects = getDataObject2(newJrMHeaderR);
                modelJournalObj.dataObjects = DataObjects;

                #region HeaderRObj
                List<JrMHeaderRObj> listJrMHeaderRObj = new();
                JrMHeaderRObj jrMHeaderRObj = new()
                {
                    TrxSubSystem = newJrMHeaderR.TrxSubSystem,
                    TrxEventCode = newJrMHeaderR.TrxEventCode,
                    TrxTypeCode = newJrMHeaderR.TrxTypeCode,
                    TrxNo = newJrMHeaderR.TrxNo,
                    TrxDt = newJrMHeaderR.TrxDt,
                    TrxOfficeCode = newJrMHeaderR.TrxOfficeCode,
                    TrxUsername = newJrMHeaderR.TrxUsername,
                    JrNo = newJrMHeaderR.JrNo,
                    JrReqDt = newJrMHeaderR.JrReqDt,
                    ErrMsg = ""
                };
                #endregion

                #region HeaderFactRObj
                jrMHeaderRObj.ListJrMHeaderFactRObj = newJrMHeaderR.ListJrMHeaderFactRObj;
                #endregion

                #region GroupDRObj
                if (newJrMHeaderR.ListJrMGroupDRObj != null)
                {
                    jrMHeaderRObj.ListJrMGroupDRObj = newJrMHeaderR.ListJrMGroupDRObj;
                }

                listJrMHeaderRObj.Add(jrMHeaderRObj);
                #endregion

                modelJournalObj.listJrmHeader = listJrMHeaderRObj;
            }

            if (string.IsNullOrWhiteSpace(journalNo))
            {
                JrContainer jrContainer = await GetJrContainer(modelJournalObj, trxPostingDate: jrMPostingDate);
                modelJournalObj.jrNo = jrContainer.JrNo;
            }
            else
            {
                modelJournalObj.jrNo = journalNo;
            }
            #endregion

            #region MODEL JOURNAL OBJ
            Dictionary<string, byte[]> DataBytes = new();
            Dictionary<string, object> objs = new();

            for (int i = 0; i < modelJournalObj.dataObjects.Count; i++)
            {
                DataBytes.Add(modelJournalObj.dataObjects.ElementAt(i).Key, ObjectHelper.ObjectToByteArray(modelJournalObj.dataObjects.ElementAt(i).Value));
            }
            modelJournalObj.dataBytes = DataBytes;
            modelJournalObj.dataObjects = objs;

            return modelJournalObj;
            #endregion
        }


        public async Task<JrMHeaderRObj> fillJrMHeaderR(ModelJournalObj modelJournalObj, JrMHeaderObj jrMHeader, DateTime jrMPostingDate, List<JrMGroupObj> jrMGroups)
        {
            #region "Create New JrMHeaderR and JrMHeaderFact"
            JrMHeaderRObj newJrMHeaderR = new();
            newJrMHeaderR.TrxSubSystem = jrMHeader.SubSystem;
            newJrMHeaderR.TrxEventCode = modelJournalObj.trxEventCode;
            newJrMHeaderR.TrxTypeCode = jrMHeader.TrxTypeCode;
            newJrMHeaderR.TrxNo = modelJournalObj.trxNo;
            newJrMHeaderR.TrxDt = modelJournalObj.trxDate.Date;
            newJrMHeaderR.TrxOfficeCode = modelJournalObj.officeCode;
            newJrMHeaderR.TrxUsername = modelJournalObj.reqUsername;
            newJrMHeaderR.JrReqDt = jrMPostingDate;

            ReqByIdObj reqByIdObj = new()
            {
                Id = jrMHeader.JrMHeaderId
            };

            ResListJrMHeaderFactObj resListJrMHeaderFactObj = await GetListJrMHeaderFactByJrMHeaderId(reqByIdObj);

            List<JrMHeaderFactObj> jrMHeaderFacts = resListJrMHeaderFactObj.jrMHeaderFacts;
            List<JrMHeaderFactRObj> jrMHeaderFactRs = new();

            Dictionary<string, List<object>> propValue = new Dictionary<string, List<object>>();

            for (int i = 0; i < modelJournalObj.dataObjects.Count; i++)
            {
                Dictionary<string, List<object>> temp = GetAllPropertyValue(modelJournalObj.dataObjects.ElementAt(i).Value, modelJournalObj.dataObjects.ElementAt(i).Key);

                for (int j = 0; j < temp.Count; j++)
                {
                    propValue.Add(temp.ElementAt(j).Key, temp.ElementAt(j).Value);
                }
            }

            for (int i = 0; i < jrMHeaderFacts.Count; i++)
            {
                JrMHeaderFactObj jrMHeaderFact = jrMHeaderFacts[i];
                JrMHeaderFactRObj newJrMHeaderFactR = new();
                newJrMHeaderFactR.HFactAlias = jrMHeaderFact.HFactAlias;
                newJrMHeaderFactR.HFactPropertyR = jrMHeaderFact.HFactProperty;
                newJrMHeaderFactR.HFactValues = propValue[jrMHeaderFact.HFactProperty][0].ToString();
                newJrMHeaderFactR.HFactType = jrMHeaderFact.HFactType;
                jrMHeaderFactRs.Add(newJrMHeaderFactR);
            }

            for (int i = 0; i < modelJournalObj.currencyRates.Count; i++)
            {
                KeyValuePair<string, decimal> currencyRate = modelJournalObj.currencyRates.ElementAt(i);
                JrMHeaderFactRObj newJrMHeaderFactR = new();
                newJrMHeaderFactR.HFactAlias = currencyRate.Key;
                newJrMHeaderFactR.HFactPropertyR = currencyRate.Key;
                newJrMHeaderFactR.HFactValues = currencyRate.Value.ToString();
                newJrMHeaderFactR.HFactType = TYPE_DECIMAL;
                jrMHeaderFactRs.Add(newJrMHeaderFactR);
            }

            newJrMHeaderR.ListJrMHeaderFactRObj = jrMHeaderFactRs;

            #endregion
            #region "Create JrMGroup"
            List<JrMGroupDRObj> jrMGroupDRs = new();

            for (int x = 0; x < jrMGroups.Count; x++)
            {
                JrMGroupObj jrMGroup = jrMGroups[x];
                #region "Get All Facts For Each Group Fact Property on this Group"
                int resultFactCount = 0;
                string resultFactProp = "";
                Dictionary<string, List<JrMGroupFactRObj>> groupFacts = new();
                ReqByIdObj JrMGroupId = new()
                {
                    Id = jrMGroup.JrMGroupId
                };

                ResListJrMGroupDFactObj resListJrMGroupDFactObj = await GetListJrMGroupDFactByJrMGroupId(JrMGroupId);
                List<JrMGroupDFactObj> jrMGroupDFacts = resListJrMGroupDFactObj.jrMGroupDFacts;

                for (int i = 0; i < jrMGroupDFacts.Count; i++)
                {
                    List<object> propFactValue = propValue[jrMGroupDFacts[i].DFactProperty];
                    if (resultFactCount == 0)
                    {
                        resultFactCount = propFactValue.Count;
                        resultFactProp = jrMGroupDFacts[i].DFactProperty;
                    }
                    else
                    {
                        if (resultFactCount != propFactValue.Count)
                        {
                            throw new AdInsCustomException("Fact Count error in group " + jrMGroup.GroupName + " " + resultFactProp + " count = " + resultFactCount + "; " + jrMGroupDFacts[i].DFactProperty + " count = " + propFactValue.Count);
                        }
                    }
                    List<JrMGroupFactRObj> lstJrMGroupFactR = new();
                    for (int j = 0; j < propFactValue.Count; j++)
                    {
                        JrMGroupFactRObj newJrMGroupFactR = new();
                        newJrMGroupFactR.DFactAlias = jrMGroupDFacts[i].DFactAlias;
                        newJrMGroupFactR.DFactType = jrMGroupDFacts[i].DFactType;
                        newJrMGroupFactR.DFactPropertyR = jrMGroupDFacts[i].DFactProperty;
                        newJrMGroupFactR.DFactValue = propFactValue[j].ToString();
                        lstJrMGroupFactR.Add(newJrMGroupFactR);
                    }
                    groupFacts.Add(jrMGroupDFacts[i].DFactProperty, lstJrMGroupFactR);
                }
                #endregion

                #region "Get All Item Values For Each Group Item Value Property on this Group"
                int resultItemValueCount = 0;
                Dictionary<string, List<JrMItemValueRObj>> groupIVs = new();

                ResListJrMItemValueObj resListJrMItemValueObj = await GetListJrMItemValueByJrMGroupId(JrMGroupId);

                List<JrMItemValueObj> jrMItemValues = resListJrMItemValueObj.jrMItemValues;

                for (int i = 0; i < jrMItemValues.Count; i++)
                {
                    List<object> propIVValue = propValue[jrMItemValues[i].IvProperty];
                    if (resultFactCount == 0)
                    {
                        resultFactCount = propIVValue.Count;
                    }
                    else
                    {
                        if (resultFactCount != propIVValue.Count)
                        {
                            throw new AdInsCustomException("Fact Count error in group " + jrMGroup.GroupName);
                        }
                    }
                    List<JrMItemValueRObj> lstJrMItemValueR = new();
                    for (int j = 0; j < propIVValue.Count; j++)
                    {
                        JrMItemValueRObj newJrMItemValueR = new()
                        {
                            IvAlias = jrMItemValues[i].IvAlias,
                            IvPropertyR = jrMItemValues[i].IvProperty,
                            IvValue = (decimal)propIVValue[j]
                        };
                        lstJrMItemValueR.Add(newJrMItemValueR);
                    }
                    groupIVs.Add(jrMItemValues[i].IvProperty, lstJrMItemValueR);
                }
                #endregion

                #region "Create New JrMGroupDR Based on resultFactCount and resultItemValueCount"
                bool exec = false;
                int maxCount = 0;
                if (resultFactCount == 0 || resultItemValueCount == 0)
                {
                    exec = true;
                    if (resultFactCount >= resultItemValueCount)
                    {
                        maxCount = resultFactCount;
                    }
                    else
                    {
                        maxCount = resultItemValueCount;
                    }
                }
                else
                {
                    if (resultFactCount == resultItemValueCount)
                    {
                        exec = true;
                        maxCount = resultFactCount;
                    }
                }
                if (exec)
                {
                    for (int i = 0; i < maxCount; i++)
                    {
                        JrMGroupDRObj newJrMGroupDR = new();
                        newJrMGroupDR.GroupName = jrMGroup.GroupName;
                        newJrMGroupDR.DSeqNo = i + 1;

                        List<JrMGroupFactRObj> jrMGroupFactRs = new();
                        List<JrMItemValueRObj> jrMItemValueRs = new();

                        for (int j = 0; j < jrMGroupDFacts.Count; j++)
                        {
                            jrMGroupFactRs.Add(groupFacts[jrMGroupDFacts[j].DFactProperty][i]);
                        }

                        for (int j = 0; j < jrMItemValues.Count; j++)
                        {
                            jrMItemValueRs.Add(groupIVs[jrMItemValues[j].IvProperty][i]);
                        }

                        newJrMGroupDR.ListJrMGroupFactRObj = jrMGroupFactRs;
                        newJrMGroupDR.ListJrMItemValueRObj = jrMItemValueRs;

                        jrMGroupDRs.Add(newJrMGroupDR);
                    }
                    newJrMHeaderR.ListJrMGroupDRObj = jrMGroupDRs;
                }
                #endregion
            }
            #endregion

            return newJrMHeaderR;
        }

        public async Task<JrContainer> GetJrContainer(ModelJournalObj modelJournalObj,
    string agrmntNo = null, DateTime? trxPostingDate = null, string Token = null)
        {
            if (string.IsNullOrWhiteSpace(Token))
            {
                Token = User.GetToken();
            }
            validateRequestJournal(modelJournalObj);

            DateTime jrMPostingDate = await getJrMPostingDate(trxPostingDate);

            string jrNo = "";
            ReqByCodeObj reqbyCodeObj = new();
            reqbyCodeObj.Code = modelJournalObj.trxCode;
            ResJrMHeaderObj resJrMHeaderObj = await GetJrMHeaderByTrxTypeCode(reqbyCodeObj);
            JrMHeaderObj jrMHeader = new()
            {
                JrMHeaderId = resJrMHeaderObj.JrMHeaderId,
                SubSystem = resJrMHeaderObj.SubSystem,
                TrxTypeCode = resJrMHeaderObj.TrxTypeCode,
                TrxDesc = resJrMHeaderObj.TrxDesc
            };

            if (jrMHeader != null)
            {
                string url = AppConfiguration.AppSetting["ConnectionStrings:Journal:URL"];
                var obj = new
                {
                    TxnCode = modelJournalObj.trxCode,
                    OfficeCode = modelJournalObj.officeCode,
                    SystemCode = modelJournalObj.moduleCode,
                    BusinessDate = jrMPostingDate
                };

                int countLoop = 0;
                while (countLoop <= 5)
                {
                    ResJournalResultObj resJournal = await HttpHelper.PostRequest<ResJournalResultObj>(url, "v2/JournalAdapter/GenerateJournalNo", Token, obj, IsCheckTypeOfT: false);
                    if (resJournal.Result.Contains("ERROR"))
                    {
                        countLoop++;
                        Thread.Sleep(2000);
                    }
                    else
                    {
                        jrNo = resJournal.Result;
                        break;
                    }
                }
                if (jrNo == null || jrNo == "")
                {
                    throw new AdInsCustomException("Error occured when generating Journal No", "500");
                }

            }
            else
            {
                throw new AdInsCustomException("Journal Media Setting Not Found");
            }
            JrContainer jrContainer = new(modelJournalObj.trxEventCode, modelJournalObj.trxCode, modelJournalObj.trxNo, modelJournalObj.trxDate,
              modelJournalObj.officeCode, modelJournalObj.reqUsername, modelJournalObj.dataObjects, jrNo, agrmntNo, jrMPostingDate);

            return jrContainer;
        }
        public static void validateRequestJournal(ModelJournalObj modelJournalObj)
        {
            if (modelJournalObj.trxCode == "" || modelJournalObj.trxNo == "" || modelJournalObj.trxDate == DateTime.MinValue || modelJournalObj.officeCode == "" || modelJournalObj.currencyRates == null || modelJournalObj.currencyRates.Count == 0 || modelJournalObj.reqUsername == "" || modelJournalObj.dataObjects == null || modelJournalObj.dataObjects.Count == 0)
            {
                throw new AdInsCustomException("Please Fill All Data That Needs for Journal", "500");
            }
        }
        public async Task<DateTime> getJrMPostingDate(DateTime? trxPostingDate)
        {
            DateTime jrMPostingDate;
            if (trxPostingDate != null)
            {
                jrMPostingDate = trxPostingDate.Value;
            }
            else
            {
                jrMPostingDate = await base.GetBusinessDateBySP();

            }
            return jrMPostingDate;
        }
        public string SendMessage<T>(T message, string refSvcTypeCode)
        {
            switch (refSvcTypeCode)
            {
                case "JR_PROTOTYPE_TO_FOU":
                    KeyValueObj kvp = message.Convert<KeyValueObj>();
                    AdIns.Prototype.BusinessService.Journal.RabbitMQService service = new AdIns.Prototype.BusinessService.Journal.RabbitMQService();
                    service.CreatePublisherModel("Integration_ait-training", "queue.journalprototypetofou", JsonConvert.DeserializeObject<Dictionary<string, object>>(AppConfiguration.AppSetting["RMQSettings:RMQConnect:QueueArgs"]));
                    service.CreateBasicProperties("application/json", kvp.GetType().ToString(), 1);

                    string msgJson = JsonConvert.SerializeObject(kvp);
                    byte[] body = Encoding.UTF8.GetBytes(msgJson);
                    try
                    {
                        service.BasicPublish("int.journal", "queue.journalprototypetofou", body);
                    }
                    finally
                    {
                        service.Disconnect(ConnectionType.PUBLISHER);
                    }
                    break;

                default:
                    throw new AdInsCustomException($"Queue Name {refSvcTypeCode.ToUpper()} doesn't exist !", "500");
            }
            return "200";
        }

        public virtual async Task SendToRabbitMq(string keyCode, object value)
        {
            #region INSERT RABBIT MQ
            KeyValueObj keyValueObj = new()
            {
                Key = keyCode,
                Value = value
            };

            SendMessage(keyValueObj, keyCode); //insert rabbit mq things
            #endregion

            #region LOGGING
            string jsonStr = Newtonsoft.Json.JsonConvert.SerializeObject(keyValueObj);
            rabbitMqLogger.Info("Send Data to RabbitMq From Amendment, Hit Date: " + DateTime.Now + " " + jsonStr);
            #endregion
        }

        public virtual async Task SendJournalDataToFOU(ModelJournalObj modelJournalObj)
        {
            await SendToRabbitMq("JR_PROTOTYPE_TO_FOU", modelJournalObj);
        }
        #endregion

        #region GET
        public static Dictionary<string, List<object>> GetAllPropertyValue(object obj, string parent = null, Dictionary<string, List<object>> tempDict = null, bool isArray = false)
        {
            #region INIT
            Dictionary<string, List<object>> result = tempDict == null ? new Dictionary<string, List<object>>() : tempDict;
            if (obj == null)
            {
                return new Dictionary<string, List<object>>();
            }
            Type objType = obj.GetType();
            PropertyInfo[] properties = objType.GetProperties();
            #endregion

            #region PROCESS
            for (int i = 0; i < properties.Length; i++)
            {
                object propValue = properties[i].GetValue(obj, null);
                var elems = propValue as IList;
                string objName;

                if (parent == null)
                {
                    objName = properties[i].Name;
                }
                else
                {
                    objName = isArray ? parent + "[]" + "." + properties[i].Name : parent + "." + properties[i].Name;
                }


                if (elems != null)
                {

                    for (int j = 0; j < elems.Count; j++)
                    {
                        GetAllPropertyValue(elems[j], objName, result, true);
                    }
                }
                else
                {
                    if (properties[i].PropertyType.Assembly == objType.Assembly)
                    {
                        GetAllPropertyValue(propValue, objName, result, false);
                    }
                    else
                    {
                        if (result.ContainsKey(objName))
                        {
                            result[objName].Add(propValue);
                        }
                        else
                        {
                            List<object> tempListObj = new();
                            tempListObj.Add(propValue);
                            result.Add(objName, tempListObj);
                        }
                    }
                }
            }
            #endregion

            #region FINALIZATION
            return result;
            #endregion
        }

        public static Dictionary<string, object> getDataObject2(JrMHeaderRObj jrMHeaderR)
        {
            AdIns.Journal.DataModel.GenericTransactionModel.TransactionHeader txnH = new();
            txnH.TxnCode = jrMHeaderR.TrxTypeCode;
            txnH.OfficeCode = jrMHeaderR.TrxOfficeCode;

            Dictionary<string, object> txnHAdditionalProperties = new();

            for (int i = 0; i < jrMHeaderR.ListJrMHeaderFactRObj.Count; i++)
            {
                txnHAdditionalProperties.Add(jrMHeaderR.ListJrMHeaderFactRObj.ElementAt(i).HFactAlias, convertValuesByType(jrMHeaderR.ListJrMHeaderFactRObj.ElementAt(i).HFactType, jrMHeaderR.ListJrMHeaderFactRObj.ElementAt(i).HFactValues));
            }
            txnH.AdditionalProperties = txnHAdditionalProperties;

            #region "Create TransactionDetail"
            List<AdIns.Journal.DataModel.GenericTransactionModel.TransactionDetail> txnDetails = new();
            List<AdIns.Journal.DataModel.GenericTransactionModel.TransactionItemValue> txnIVs = new();
            if (jrMHeaderR.ListJrMGroupDRObj != null)
            {
                for (int i = 0; i < jrMHeaderR.ListJrMGroupDRObj.Count; i++)
                {
                    AdIns.Journal.DataModel.GenericTransactionModel.TransactionDetail txnDet = new();
                    txnDet.DetailSeqNo = jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).DSeqNo;
                    txnDet.GroupName = jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).GroupName;

                    #region "Detail Additional Properties From Group Facts"
                    Dictionary<string, object> txnDAdditionalProperties = new();

                    for (int j = 0; j < jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).ListJrMGroupFactRObj.Count; j++)
                    {
                        txnDAdditionalProperties.Add(jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).ListJrMGroupFactRObj.ElementAt(j).DFactAlias, convertValuesByType(jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).ListJrMGroupFactRObj.ElementAt(j).DFactType, jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).ListJrMGroupFactRObj.ElementAt(j).DFactValue));
                    }
                    #endregion

                    #region "Detail Item Values"
                    List<AdIns.Journal.DataModel.GenericTransactionModel.TransactionItemValue> thisGroupTxnIVs = new();

                    for (int k = 0; k < jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).ListJrMItemValueRObj.Count; k++)
                    {
                        AdIns.Journal.DataModel.GenericTransactionModel.TransactionItemValue txnIVal = new AdIns.Journal.DataModel.GenericTransactionModel.TransactionItemValue();
                        txnIVal.PropertyName = jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).ListJrMItemValueRObj.ElementAt(k).IvAlias;
                        txnIVal.Value = jrMHeaderR.ListJrMGroupDRObj.ElementAt(i).ListJrMItemValueRObj.ElementAt(k).IvValue;
                        txnIVal.TxnDetail = txnDet;
                        thisGroupTxnIVs.Add(txnIVal);
                        txnIVs.Add(txnIVal);
                    }
                    #endregion

                    txnDet.Properties = txnDAdditionalProperties;
                    txnDet.TxnHeader = txnH;
                    txnDet.TxnItemValues = thisGroupTxnIVs.ToArray();
                    txnDetails.Add(txnDet);
                }
            }
            #endregion

            txnH.TxnDetails = txnDetails.ToArray();

            Dictionary<string, object> dataObject = new();
            dataObject.Add("txnH", txnH);
            dataObject.Add("txnD", txnDetails.ToArray());
            dataObject.Add("txnIV", txnIVs.ToArray());

            return dataObject;
        }
        #endregion

        #region PRIVATE
        private static object convertValuesByType(string objType, string objValue)
        {
            string factType = objType;
            object value = null;
            switch (factType)
            {
                case TYPE_STRING:
                    value = objValue;
                    break;
                case TYPE_DECIMAL:
                    value = decimal.Parse(objValue);
                    break;
                case TYPE_INT32:
                    value = int.Parse(objValue);
                    break;
                case TYPE_INT64:
                    value = long.Parse(objValue);
                    break;

            }
            return value;
        }

        private async Task<ResJrMHeaderObj> GetJrMHeaderByTrxTypeCode(ReqByCodeObj reqbyCodeObj)
        {
            string url = AppConfiguration.AppSetting["ConnectionStrings:Foundation:URL"];
            ResJrMHeaderObj response = await HttpHelper.PostRequest<ResJrMHeaderObj>(url, "v1/Journal/GetJrMHeaderByTrxTypeCode", User.GetToken(), reqbyCodeObj);
            return response;
        }

        private async Task<ResListJrMGroupObj> GetListJrMGroupByJrMHeaderId(ReqByIdObj reqByIdObj)
        {
            string url = AppConfiguration.AppSetting["ConnectionStrings:Foundation:URL"];
            ResListJrMGroupObj response = await HttpHelper.PostRequest<ResListJrMGroupObj>(url, "v1/Journal/GetListJrMGroupByJrMHeaderId", User.GetToken(), reqByIdObj);
            return response;
        }

        private async Task<ResListJrMHeaderFactObj> GetListJrMHeaderFactByJrMHeaderId(ReqByIdObj reqByIdObj)
        {
            string url = AppConfiguration.AppSetting["ConnectionStrings:Foundation:URL"];
            ResListJrMHeaderFactObj response = await HttpHelper.PostRequest<ResListJrMHeaderFactObj>(url, "v1/Journal/GetListJrMHeaderFactByJrMHeaderId", User.GetToken(), reqByIdObj);
            return response;
        }
        private async Task<ResListJrMGroupDFactObj> GetListJrMGroupDFactByJrMGroupId(ReqByIdObj reqByIdObj)
        {
            string url = AppConfiguration.AppSetting["ConnectionStrings:Foundation:URL"];
            ResListJrMGroupDFactObj response = await HttpHelper.PostRequest<ResListJrMGroupDFactObj>(url, "v1/Journal/GetListJrMGroupDFactByJrMGroupId", User.GetToken(), reqByIdObj);
            return response;
        }
        private async Task<ResListJrMItemValueObj> GetListJrMItemValueByJrMGroupId(ReqByIdObj reqByIdObj)
        {
            string url = AppConfiguration.AppSetting["ConnectionStrings:Foundation:URL"];
            ResListJrMItemValueObj response = await HttpHelper.PostRequest<ResListJrMItemValueObj>(url, "v1/Journal/GetListJrMItemValueByJrMGroupId", User.GetToken(), reqByIdObj);
            return response;
        }
        #endregion


    }
}
