using Gorse.NET.Models;

namespace Gorse.NET.Tests;

public partial class Tests
{
    private static Feedback[] CreateFeedbacks() =>
    [
        new() { FeedbackType = "watch", UserId = "2000", ItemId = "1", Value = 1.0, Timestamp = DateTime.UtcNow },
        new() { FeedbackType = "watch", UserId = "2000", ItemId = "1060", Value = 2.0, Timestamp = DateTime.UtcNow },
        new() { FeedbackType = "watch", UserId = "2000", ItemId = "11", Value = 3.0, Timestamp = DateTime.UtcNow },
    ];

    [Test]
    public void TestFeedback()
    {
        var feedbacks = CreateFeedbacks();
        foreach (var fb in feedbacks)
        {
            client.DeleteUserItemFeedbacksWithFeedbackType(userId: fb.UserId, itemId: fb.ItemId, feedbackType: fb.FeedbackType);
        }
        var rowAffected = client.InsertFeedback(feedbacks);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(3));
        foreach (var fb in feedbacks)
        {
            var stored = client.GetUserItemFeedbacksWithFeedbackType(fb.UserId, fb.ItemId, fb.FeedbackType);
            Assert.That(stored.Value, Is.EqualTo(fb.Value));
        }
    }

    [Test]
    public async Task TestFeedbackAsync()
    {
        var feedbacks = CreateFeedbacks();
        foreach (var fb in feedbacks)
        {
            await client.DeleteUserItemFeedbacksWithFeedbackTypeAsync(userId: fb.UserId, itemId: fb.ItemId, feedbackType: fb.FeedbackType);
        }
        var rowAffected = await client.InsertFeedbackAsync(feedbacks);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(3));
        foreach (var fb in feedbacks)
        {
            var stored = await client.GetUserItemFeedbacksWithFeedbackTypeAsync(fb.UserId, fb.ItemId, fb.FeedbackType);
            Assert.That(stored.Value, Is.EqualTo(fb.Value));
        }
    }
}
