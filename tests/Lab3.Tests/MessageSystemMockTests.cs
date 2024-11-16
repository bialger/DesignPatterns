using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Loggers;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Writers;
using NSubstitute;
using Xunit;

namespace Lab3.Tests;

public class MessageSystemMockTests
{
    [Fact]
    public void PassMessage_ShouldNotPass_WhenImportanceLevelIsLessThanInFilter()
    {
        var minImportanceLevel = new ImportanceLevel(3);
        var badMessage = new Message("Rewrite this", "Please, rewrite this project in Rust.", new ImportanceLevel(2));
        var topicBuilder = new Topic.TopicBuilder();
        IMessageEndpoint substituteEndpoint = Substitute.For<IMessageEndpoint>();
        IAddressee endpointAddressee = new EndpointAddressee(substituteEndpoint);
        var filteringAddressee = new FilteringAddressee(endpointAddressee, minImportanceLevel);
        Topic topic = topicBuilder
            .AddAddressee(filteringAddressee)
            .SetName("Good ideas")
            .Build();

        TopicSendMessageResult result = topic.PassMessage(badMessage);

        Assert.IsType<TopicSendMessageResult.Failure>(result);
        substituteEndpoint.DidNotReceive().SendMessage(Arg.Any<string>());
    }

    [Fact]
    public void PassMessage_ShouldLog_WhenMessageSendViaLoggingAddressee()
    {
        var goodMessage = new Message("Network", "Please, fix the network connection ASAP.", new ImportanceLevel(0));
        var topicBuilder = new Topic.TopicBuilder();
        ILogger substituteLogger = Substitute.For<ILogger>();
        IMessageEndpoint substituteEndpoint = Substitute.For<IMessageEndpoint>();
        IAddressee endpointAddressee = new EndpointAddressee(substituteEndpoint);
        var loggingAddressee = new LoggingAddressee(endpointAddressee, substituteLogger);
        Topic topic = topicBuilder
            .AddAddressee(loggingAddressee)
            .SetName("Company Ltd")
            .Build();

        TopicSendMessageResult result = topic.PassMessage(goodMessage);

        Assert.IsType<TopicSendMessageResult.Success>(result);
        substituteLogger.Received().Log($"Sending message: {goodMessage}");
    }

    [Fact]
    public void SendMessage_ShouldWriteProperly_WhenMessageSendViaMessenger()
    {
        var goodMessage = new Message("Network", "Please, fix the network connection ASAP.", new ImportanceLevel(0));
        IWriter substituteWriter = Substitute.For<IWriter>();
        var messenger = new Messenger(substituteWriter);

        messenger.SendMessage(goodMessage.ToString());

        substituteWriter.Received().WriteLine($"Messenger: {goodMessage}");
    }
}