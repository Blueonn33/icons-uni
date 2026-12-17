using icons_uni.Data.Enums;
using icons_uni.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace icons_uni.Data.EntityTypeConfigurations
{
    public class ReviewEntityTypeConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            List<Review> reviews = new List<Review>()
            {
                new Review
                {
                    Id = 1,
                    Comment = "Чудесна снимка",
                    Rating = ReviewRatingEnum.Excellent,
                    IconId = 1,
                    UserId = "a10da697-768a-4f6e-a33f-9334218d87d3"
                },
                new Review
                {
                    Id = 2,
                    Comment = "Става",
                    Rating = ReviewRatingEnum.VeryGood,
                    IconId = 1,
                    UserId = "f19df750-f99b-4008-b404-7f03cf19e1eb"
                },
                new Review
                {
                    Id = 3,
                    Comment = "Добра снимка",
                    Rating = ReviewRatingEnum.VeryGood,
                    IconId = 2,
                    UserId = "f19df750-f99b-4008-b404-7f03cf19e1eb"
                }
            };

            builder.HasData(reviews);
        }
    }
}
