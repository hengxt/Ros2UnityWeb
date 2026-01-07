mergeInto(LibraryManager.library, {

  LoadROSLib: function () {
    var script = document.createElement('script');
    script.type = 'text/javascript';
    script.src = 'https://cdn.jsdelivr.net/npm/roslib/build/roslib.min.js';
    document.head.appendChild(script);
  },

  // 初始化 ROS 连接
  InitROS: function (ip, port) {
    if (typeof ROSLIB === 'undefined') {
      console.error("ROSLib.js is not loaded. Call LoadROSLib first.");
      return;
    }
    const ROS_HOST = UTF8ToString(ip);
    const ROS_PORT = UTF8ToString(port);
    if (window.ros && typeof window.ros !== 'undefined') {
      try {
        window.ros.close();
        console.log("Existing ROS connection closed.");
      } catch (error) {
        console.error("Error closing existing ROS connection:", error);
      }
    }
    try {
      window.ros = new ROSLIB.Ros();
      window.ros.on('connection', () => {
        console.log(`Connected to ROS at ws://${ROS_HOST}:${ROS_PORT}`);
        window.rosIP = ROS_HOST;
        window.rosPort = ROS_PORT;
        SendMessage('RosConnector', "ConnectStatus", 200);
      });
      window.ros.on('error', (error) => {
        console.error('Error connecting to ROS:', error);
        SendMessage('RosConnector', "ConnectStatus", 500);
      });
      window.ros.on('close', () => {
        console.log('Connection to ROS closed.');
      });
      window.ros.connect(`ws://${ROS_HOST}:${ROS_PORT}`);
      window.rosPublishers = {};
      window.rosServices = {};
      window.topics = {};
    } catch (error) {
      console.error('Failed to create ROS connection:', error);
      SendMessage('RosConnector', "ConnectStatus", 501);
    }
    window.rosPublishers = {};
    window.rosServices = {};
    window.topics = {};
  },


  // 存储已注册的服务
  RegisterRosService: function (serviceName, serviceType) {
    if (typeof ROSLIB === 'undefined') {
      console.error("ROSLib.js is not loaded. Call LoadROSLib first.");
      return;
    }
    const serviceNameStr = UTF8ToString(serviceName);
    const serviceTypeStr = UTF8ToString(serviceType);
    tmp = window.rosServices[serviceNameStr];
    if (typeof tmp === 'undefined') {
      window.rosServices[serviceNameStr] = new ROSLIB.Service({
        ros: window.ros,
        name: serviceNameStr,
        serviceType: serviceTypeStr
      });
      console.log(`Registered service: ${serviceNameStr}, serviceType: ${serviceTypeStr}`);
    }
  },

  // 发送服务请求
  SendServiceMessage: function (serviceName, requestJson, callbackFunc) {
    if (typeof ROSLIB === 'undefined') {
      console.error("ROSLib.js is not loaded. Call LoadROSLib first.");
      return;
    }
    const serviceNameStr = UTF8ToString(serviceName);
    const requestStr = UTF8ToString(requestJson);
    const callbackFuncStr = UTF8ToString(callbackFunc);
    const service = window.rosServices[serviceNameStr];
    if (typeof service === 'undefined') {
      console.error(`Service ${serviceNameStr} is not registered. Call RegisterRosService first.`);
      return;
    }
    const request = new ROSLIB.ServiceRequest(JSON.parse(requestStr));
    // 调用服务
    service.callService(request, (response) => {
      console.log(`Service response from ${serviceNameStr}:`, response);
      // 将响应数据传递回 Unity
      const responseJson = JSON.stringify(response);
      SendMessage('RosService', callbackFunc, responseJson);
    });
  },

  // 注册发布者
  RegisterPublisher: function (topicName, messageType) {
    if (typeof ROSLIB === 'undefined') {
      console.error("ROSLib.js is not loaded. Call LoadROSLib first.");
      return;
    }
    const topicNameStr = UTF8ToString(topicName);
    const messageTypeStr = UTF8ToString(messageType);
    tmp = window.rosPublishers[topicNameStr];
    if (typeof tmp === 'undefined') {
      window.rosPublishers[topicNameStr] = new ROSLIB.Topic({
        ros: window.ros,
        name: topicNameStr,
        messageType: messageTypeStr
      });
      console.log(`Registered publisher for topic: ${topicNameStr}, messageType: ${messageTypeStr}`);
    }
  },

  // 发布消息
  Publish: function (topicName, messageJson) {
    if (typeof ROSLIB === 'undefined') {
      console.error("ROSLib.js is not loaded. Call LoadROSLib first.");
      return;
    }
    const topicNameStr = UTF8ToString(topicName);
    const messageStr = UTF8ToString(messageJson);
    const publisher = window.rosPublishers[topicNameStr];
    if (!publisher) {
      console.error(`No publisher found for topic: ${topicNameStr}. Make sure to call RegisterPublisher first.`);
      return;
    }
    // 创建消息对象
    const message = new ROSLIB.Message(JSON.parse(messageStr));
    // 发布消息
    publisher.publish(message);
    // console.log(`Published message on topic ${topicNameStr}:`, message);
  },

  // 添加一个新的异步处理函数
  HandleLargeMessage: function (topicName, messageType, callbackFunc) {
    const topicNameStr = UTF8ToString(topicName);
    const messageTypeStr = UTF8ToString(messageType);
    const callbackFuncStr = UTF8ToString(callbackFunc);

    // 使用setTimeout确保在主线程空闲时处理大消息
    setTimeout(function () {
      try {
        SendMessage('RosSubscriber', callbackFuncStr, messageJson);
      } catch (e) {
        console.error("处理大型消息失败:", e);
      }
    }, 0);

    return true;
  },

  SubscribeROSTopicPtr: function (topicName, messageType, className , callbackFunc)
  {
    if (typeof ROSLIB === 'undefined') {
      console.error("ROSLib.js is not loaded. Call LoadROSLib first.");
      return;
    }
    const topicNameStr = UTF8ToString(topicName);
    const messageTypeStr = UTF8ToString(messageType);
    const classNameStr = UTF8ToString(className);
    const callbackFuncStr = UTF8ToString(callbackFunc);
    const topic = new ROSLIB.Topic({
      ros: window.ros,
      name: topicNameStr,
      messageType: messageTypeStr
    });
    topic.subscribe(function (message) {
      try {
        // console.log(`${topicNameStr}, ${messageTypeStr}, ${classNameStr}, ${callbackFuncStr}`)
        const messageJson = JSON.stringify(message);
        var buffer = Module._malloc(messageJson.length + 1);
        stringToUTF8(messageJson, buffer, messageJson.length + 1);
        SendMessage(classNameStr, callbackFuncStr, buffer.toString());
      } catch (e) {
        console.error("An error occurred while processing the message:", e);
        if (buffer) {
          Module._free(buffer);
        }
      } finally {
        if (buffer) {
          Module._free(buffer);
        }
      }
    });
    window.topics[topicNameStr] = topic;
    console.log(`Subscribed to ${topicNameStr}`);
  },


  SubscribeROSTopic: function (topicName, messageType, className, callbackFunc)
  {
    if (typeof ROSLIB === 'undefined') {
      console.error("ROSLib.js is not loaded. Call LoadROSLib first.");
      return;
    }
    const topicNameStr = UTF8ToString(topicName);
    const messageTypeStr = UTF8ToString(messageType);
    const classNameStr = UTF8ToString(className);
    const callbackFuncStr = UTF8ToString(callbackFunc);
    const topic = new ROSLIB.Topic({
      ros: window.ros,
      name: topicNameStr,
      messageType: messageTypeStr
    });
    topic.subscribe(function (message) {
      try {
        // console.log(`${topicNameStr}, ${messageTypeStr}, ${classNameStr}, ${callbackFuncStr}`)
        const messageJson = JSON.stringify(message);
        SendMessage(classNameStr, callbackFuncStr, messageJson);
      } catch (e) {
        console.error("An error occurred while processing the message:", e);
      }
    });
    window.topics[topicNameStr] = topic;
    console.log(`Subscribed to ${topicNameStr}`);
  }

});