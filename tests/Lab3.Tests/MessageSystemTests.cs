using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;
using Xunit;

namespace Lab3.Tests;

public class MessageSystemTests
{
    [Fact]
    public void SendMessage_ShouldBeUnread_WhenSentToUser()
    {
        var goodMessage = new Message("Lets go out", "Hi, how's going? Lets go out today", new ImportanceLevel(2));
        var user = new User();

        user.SendMessage(goodMessage.ToString());
        MessageCheckResult result = user.CheckMessage(goodMessage.ToString());

        Assert.IsType<MessageCheckResult.Contains>(result);
        Assert.False(((MessageCheckResult.Contains)result).IsRead);
    }

    [Fact]
    public void SendMessage_ShouldBeRead_WhenUserReadsMessage()
    {
        var goodMessage = new Message("Lets go out", "Hi, how's going? Lets go out today", new ImportanceLevel(2));
        var user = new User();

        user.SendMessage(goodMessage.ToString());
        user.ReadMessage(goodMessage.ToString());
        MessageCheckResult result = user.CheckMessage(goodMessage.ToString());

        Assert.IsType<MessageCheckResult.Contains>(result);
        Assert.True(((MessageCheckResult.Contains)result).IsRead);
    }

    [Fact]
    public void ReadMessage_ShouldFail_WhenUserReadsMessageTwice()
    {
        var goodMessage = new Message("Lets go out", "Hi, how's going? Lets go out today", new ImportanceLevel(2));
        var user = new User();

        user.SendMessage(goodMessage.ToString());
        user.ReadMessage(goodMessage.ToString());
        UserReadMessageResult result = user.ReadMessage(goodMessage.ToString());

        Assert.IsType<UserReadMessageResult.AlreadyReadFailure>(result);
    }

    [Fact]
    public void PassMessage_ShouldSendOnce_WhenUserIsSentTwoSameMessagesViaOneTopicButDifferentImportance()
    {
        var minImportanceLevel = new ImportanceLevel(3);
        var badMessage = new Message("Rewrite this", "Please, rewrite this project in Rust.", new ImportanceLevel(2));
        var goodMessage = new Message("Rewrite this", "Please, rewrite this project in Rust.", new ImportanceLevel(3));
        var topicBuilder = new Topic.TopicBuilder();
        var userEndpoint = new User();
        IAddressee endpointAddressee = new EndpointAddressee(userEndpoint);
        var filteringAddressee = new FilteringAddressee(endpointAddressee, minImportanceLevel);
        Topic topic = topicBuilder
            .AddAddressee(filteringAddressee)
            .AddAddressee(endpointAddressee)
            .SetName("Good ideas")
            .Build();

        TopicSendMessageResult result = topic.PassMessage(badMessage);
        MessageCheckResult checkResult = userEndpoint.CheckMessage(goodMessage.ToString());

        Assert.IsType<TopicSendMessageResult.Failure>(result);
        Assert.IsType<MessageCheckResult.Contains>(checkResult);
        Assert.Single(userEndpoint.Messages);
    }
}
