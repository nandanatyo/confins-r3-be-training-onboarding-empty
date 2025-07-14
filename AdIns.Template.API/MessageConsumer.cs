
//using AdIns.Util.Setting;
//using Newtonsoft.Json;
//using RabbitMQ.Client;
//using System.Collections.Generic;
//using System.IO;
//using System.Net;
//using System.Text;
//using System;
//using Microsoft.Extensions.Configuration;
//using AdIns.Template.Common;
//using AdIns.Template.DTO.Request.Model;
//using AdIns.Foundation.DTO.Response.Generic;
//using AdIns.Foundation.DTO.CustomObj.RabbitMQ;

//namespace AdIns.Template.API
//{
//    public class MessageConsumer
//    {
//        private readonly IModel _channel;
//        private readonly IConfiguration _config;
//        private readonly Dictionary<string, ExchangeOptions> exchangeDict;

//        public MessageConsumer(IModel channel, IConfiguration configuration)
//        {
//            _channel = channel;
//            _config = configuration;
//            this.exchangeDict = exchangeDict;
//        }

//        public void HandleBasicDeliver(string consumerTag, ulong deliveryTag, bool redelivered, string exchange, string routingKey, IBasicProperties properties, ReadOnlyMemory<byte> body)
//        {
//            byte[] bodyByte = body.ToArray();
//            string jsondata = Encoding.UTF8.GetString(bodyByte);

//            try
//            {
//                if (string.Equals(exchange, _config["Queue:Exchange:Name"], StringComparison.OrdinalIgnoreCase))
//                {
//                    jsondata = SendToRabbitMQ(deliveryTag, exchange, routingKey, jsondata, consumerTag);
//                }
//                else
//                {
//                    Console.WriteLine("Exchange: " + exchange?.ToLower() + " with queue: " + routingKey?.ToLower() + " not found!");
//                    _channel.BasicReject(deliveryTag, false);
//                }
//            }
//            catch
//            {
//                _channel.BasicReject(deliveryTag, false);
//            }
//        }

//        private string SendToRabbitMQ(ulong deliveryTag, string exchange, string routingKey, string jsondata, string consumerTag)
//        {
//            ExchangeOptions exchangeOptions = exchangeDict[exchange];
//            if (exchangeOptions.Type == "fanout")
//            {
//                jsondata = JsonConvert.SerializeObject(new RabbitMqObj { json = jsondata });
//                switch (consumerTag)
//                {
//                    case "queue.errordata":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "Integration/ReceiveErrorMessage");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    case "queue.moudata":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "Integration/ReceiveMouData");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    case "queue.rcvexposuredata":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "Workflow/ReceiveRequestExposureR2ToR3");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    case "queue.mirrorlos":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "Integration/ReceiveMirrorData");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    case "queue.sendcustdata":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "v1/Cust/AddEditCust");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    default:
//                        _channel.BasicReject(deliveryTag, false);
//                        break;
//                }
//            }
//            else if (exchangeOptions.Type == "direct")
//            {
//                switch (routingKey.ToLower())
//                {
//                    case "queue.errordata":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "Integration/ReceiveErrorMessage");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    case "queue.moudata":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "Integration/ReceiveMouData");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    case "queue.rcvexposuredata":
//                        jsondata = SerializeJsonAndPostReqRMQ(exchange, routingKey, jsondata, "Workflow/ReceiveRequestExposureR2ToR3");
//                        _channel.BasicAck(deliveryTag, false);
//                        break;
//                    default:
//                        _channel.BasicReject(deliveryTag, false);
//                        break;
//                }
//            }


//            return jsondata;
//        }

//        private static string SerializeJsonAndPostReqRMQ(string exchange, string routingKey, string jsondata, string APIPath)
//        {
//            string baseUrl = AppConfiguration.AppSetting["ConnectionStrings:INTEGRATION:URL"];
//            jsondata = JsonConvert.SerializeObject(new RabbitMqObj() { json = jsondata });
//            Console.WriteLine(string.Concat("Message received from the exchange ", exchange, ", Routing message to: ", routingKey?.ToLower()));
//            _ = PostRequest<ResponseSuccessObj>(baseUrl, APIPath, jsondata);
//            return jsondata;
//        }

//        public static T PostRequest<T>(string BaseUrl, string APIPath, string jsondata)
//        {
//            HttpWebRequest request = WebRequest.CreateHttp(string.Format("{0}{1}", BaseUrl, APIPath));
//            request.Method = "POST";
//            request.ContentType = "application/json";

//            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
//            {
//                streamWriter.Write(jsondata);
//            }

//            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
//            using (Stream responseStream = response.GetResponseStream())
//            {
//                StreamReader reader = new StreamReader(responseStream, Encoding.UTF8);
//                var tempString = reader.ReadToEnd();
//                var temp = JsonConvert.DeserializeObject<T>(tempString);
//                return temp;
//            }
//        }
//    }
//}
