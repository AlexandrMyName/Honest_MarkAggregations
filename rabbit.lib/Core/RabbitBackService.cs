using RabbitMQ.Client.Events; 
using System.Text.Json;
using RabbitMQ.Client;
using System.Text;

namespace rabbit_lib.Core
{

    public class RabbitBackService //: IRabbitMqService
    {

        private string _hostName;
        private string _hostPort;

        private bool _serviceRunning;

        private IConnection? _connection;
        private IChannel? _channel;
        private ConnectionFactory? _connectionFactory;

        public Dictionary<string, Action<string>> OnGettingMessagesCollect = new();

        public bool IsConnected => _connection != null ?  _connection.IsOpen   : false;  


        public RabbitBackService(string serverName, string port) {

            _hostName = serverName;
            _hostPort      = port;
        }


        public Dictionary<string, Action<string>> AddReceivedQueueAction(string queueName, Action<string> actionOnReceivedMsg)
        {

            if(! OnGettingMessagesCollect.TryAdd(queueName, actionOnReceivedMsg))
            {
                if( OnGettingMessagesCollect.TryGetValue(queueName, out var action))
                {
                    action = actionOnReceivedMsg;
                }  
            } 
            return OnGettingMessagesCollect;
        }


        public bool ServiceRunning => _serviceRunning;


        public async Task<bool> InitService()
        {
            if(string.IsNullOrEmpty(_hostName) || string.IsNullOrEmpty(_hostPort) || IsConnected)
            {
                return IsConnected;
            }

            try
            {


                _connectionFactory = new ConnectionFactory() { HostName = _hostName  };
                _connectionFactory.HandshakeContinuationTimeout = TimeSpan.FromSeconds(3);
                _connection = await _connectionFactory.CreateConnectionAsync();


                _channel = await _connection.CreateChannelAsync(); 
               
            }
            catch (Exception ex) {
               
            } 

            return IsConnected;
        }


        public async Task SendMessage(object obj, string queueName)
        {
            try
            {
                 
                var message = JsonSerializer.Serialize(obj);
                await SendMessageAsync(message, queueName);




            }
            catch (Exception ex)
            {

            }
        }

        public async Task SendMessageAsync(string message,string queueName)
        {

            try
            {
                if (_channel == null || _connectionFactory == null || _connection == null) return;
 
                var factory = new ConnectionFactory() { HostName = _hostName };
               
                await _channel.QueueDeclareAsync(queue: queueName,
                                   durable: false,
                                   exclusive: false,
                                   autoDelete: false,
                                   arguments: null);

                var body = Encoding.UTF8.GetBytes(message);
                     
                await _channel.BasicPublishAsync ( exchange: "", routingKey: queueName, body: body);
              
            }
            catch(Exception ex)
            {

            } 
        }

        public async Task<bool> RunReceivingQueueAsync(string queueName)
        {
            if (_channel == null || _connectionFactory == null || _connection == null) return false;

            try
            {
                await _channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

                var consumer = new AsyncEventingBasicConsumer(_channel);

                consumer.ReceivedAsync += (model, ea) =>
                {
                     
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body); 

                    if (OnGettingMessagesCollect.TryGetValue(queueName, out var action))
                    {
                        
                       action?.Invoke(message);
                       _channel.BasicAckAsync(ea.DeliveryTag , false);
                    } 

                    return Task.FromResult(true);
                };

               await _channel.BasicConsumeAsync(
                    queue: queueName,
                    autoAck: false,
                    consumer: consumer);
                return true;
            }
            catch(Exception ex)
            {

            }
            return false;
        }

       
    }
}
