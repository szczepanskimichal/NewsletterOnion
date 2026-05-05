using NewsletterOnion.Core._1_ApplicationServices;
using NewsletterOnion.Core._2_DomainServices;
using NewsletterOnion.Core._3_DomainModel;

namespace NewsletterOnion.Test
{
    public class NewsletterServiceTest
    {
        [Test]
        public async Task TestInvalidEmail()
        {
            // arrange
            var service = new NewsletterService(null, null);

            // act
            var result = await service.SubscribeAsync("terje");

            // assert
            Assert.That(!result.IsSuccess);
            Assert.That(result.Message, Is.EqualTo( "Invalid email"));
        }

        class SubscriptionRepositoryMock : ISubscriptionRepository
        {
            public Task<Subscription?> GetByEmailAsync(string email)
            {
                var subscription = new Subscription();
                subscription.IsConfirmed = true;
                return Task.FromResult(subscription)!;
            }

            public Task AddAsync(Subscription subscription)
            {
                return Task.CompletedTask;
            }
        }
        
        [Test]

        public async Task TestAleredyRegistered()
        {
            //arrange
            var mockRepo=new SubscriptionRepositoryMock();
            var service = new NewsletterService(mockRepo, null);
            
            //act
            var result = await service.SubscribeAsync("michalszczepanski07@gmail.com");
            //assert
            Assert.That(!result.IsSuccess);
            Assert.That(result.Message, Is.EqualTo( "Already subscribed"));
        }
    }
}
