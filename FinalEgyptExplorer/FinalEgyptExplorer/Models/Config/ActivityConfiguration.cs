using FinalEgyptExplorer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Configuration
{
    internal class ActivityConfiguration : IEntityTypeConfiguration<Activity>
    {
        public void Configure(EntityTypeBuilder<Activity> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.OwnsOne(a => a.TimeSlot, ts =>
            {
                ts.Property(t => t.StartTime)
                  .HasColumnName("StartTime")
                  .IsRequired();
                ts.HasData(
              new { ActivityId = 1, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0) },
new { ActivityId = 2, StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(14, 30, 0) },
new { ActivityId = 3, StartTime = new TimeSpan(15, 0, 0), EndTime = new TimeSpan(17, 0, 0) },
new { ActivityId = 4, StartTime = new TimeSpan(8, 30, 0), EndTime = new TimeSpan(11, 0, 0) },
new { ActivityId = 5, StartTime = new TimeSpan(11, 30, 0), EndTime = new TimeSpan(13, 30, 0) },
new { ActivityId = 6, StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 30, 0) },
new { ActivityId = 7, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 30, 0) },
new { ActivityId = 8, StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(13, 30, 0) },
new { ActivityId = 9, StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(17, 0, 0) },
new { ActivityId = 10, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0) },
new { ActivityId = 11, StartTime = new TimeSpan(12, 30, 0), EndTime = new TimeSpan(14, 0, 0) },
new { ActivityId = 12, StartTime = new TimeSpan(15, 0, 0), EndTime = new TimeSpan(17, 30, 0) },
new { ActivityId = 13, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0) },
new { ActivityId = 14, StartTime = new TimeSpan(10, 30, 0), EndTime = new TimeSpan(12, 30, 0) },
new { ActivityId = 15, StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 0, 0) },
new { ActivityId = 16, StartTime = new TimeSpan(15, 30, 0), EndTime = new TimeSpan(17, 0, 0) },
new { ActivityId = 17, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(10, 30, 0) },
new { ActivityId = 18, StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(13, 0, 0) },
new { ActivityId = 19, StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
new { ActivityId = 20, StartTime = new TimeSpan(16, 30, 0), EndTime = new TimeSpan(18, 0, 0) },
new { ActivityId = 21, StartTime = new TimeSpan(9, 30, 0), EndTime = new TimeSpan(11, 30, 0) },
new { ActivityId = 22, StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(14, 0, 0) },
new { ActivityId = 23, StartTime = new TimeSpan(15, 0, 0), EndTime = new TimeSpan(17, 0, 0) },
new { ActivityId = 24, StartTime = new TimeSpan(8, 30, 0), EndTime = new TimeSpan(10, 0, 0) },
new { ActivityId = 25, StartTime = new TimeSpan(10, 30, 0), EndTime = new TimeSpan(12, 30, 0) },
new { ActivityId = 26, StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 30, 0) },
new { ActivityId = 27, StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(18, 0, 0) },
new { ActivityId = 28, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(9, 30, 0) },
new { ActivityId = 29, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(11, 30, 0) },
new { ActivityId = 30, StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(13, 30, 0) },
new { ActivityId = 31, StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
new { ActivityId = 32, StartTime = new TimeSpan(16, 30, 0), EndTime = new TimeSpan(18, 30, 0) },
new { ActivityId = 33, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(10, 30, 0) },
new { ActivityId = 34, StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(13, 0, 0) },
new { ActivityId = 35, StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
new { ActivityId = 36, StartTime = new TimeSpan(18, 30, 0), EndTime = new TimeSpan(20, 0, 0) }

          );
                ts.Property(t => t.EndTime)
                  .HasColumnName("EndTime")
                  .IsRequired();


            });


            builder.HasOne(a => a.TripPackages)
                   .WithMany(tp => tp.Activities)
                   .HasForeignKey(a => a.TripPackageId);

            builder.ToTable("Activities");


            builder.HasData(LoadActivites());
        }

        private List<Activity> LoadActivites()
        {

            return new List<Activity> {
        new Activity{ Id = 1, Name = "Nile River Cruise", TripPackageId = 1 },
        new Activity { Id = 2, Name = "Karnak Temple Tour", TripPackageId = 1 },
        new Activity { Id = 3, Name = "Luxor Market Visit", TripPackageId = 1         },

        new Activity { Id = 4, Name = "Pyramids of Giza Tour", TripPackageId = 2      },
        new Activity { Id = 5, Name = "Sphinx Exploration", TripPackageId = 2        },
        new Activity { Id = 6, Name = "Egyptian Museum Visit", TripPackageId = 2     },

        new Activity { Id = 7, Name = "Alexandria Library Tour", TripPackageId = 3},
        new Activity { Id = 8, Name = "Citadel of Qaitbay Visit", TripPackageId = 3 },
        new Activity { Id = 9, Name = "Corniche Walk", TripPackageId = 3                          },

        new Activity { Id = 10, Name = "Philae Temple Tour", TripPackageId = 4                },
        new Activity { Id = 11, Name = "Aswan High Dam Visit", TripPackageId = 4          },
        new Activity { Id = 12, Name = "Nubian Village Tour", TripPackageId = 4           },

        new Activity { Id = 13, Name = "Valley of the Kings", TripPackageId = 5       },
        new Activity { Id = 14, Name = "Hatshepsut Temple Visit", TripPackageId = 5       },
        new Activity { Id = 15, Name = "Felucca Sailing", TripPackageId = 5                },

        new Activity { Id = 16, Name = "Abu Simbel Excursion", TripPackageId = 6          },
        new Activity { Id = 17, Name = "Aswan Souq Visit", TripPackageId = 6              },
        new Activity { Id = 18, Name = "Elephantine Island Boat Ride", TripPackageId =6    },

        new Activity { Id = 19, Name = "Siwa Oasis Safari", TripPackageId = 7             },
        new Activity { Id = 20, Name = "Salt Lake Visit", TripPackageId = 7               },
        new Activity { Id = 21, Name = "Mountain of the Dead Hike", TripPackageId = 7     },

        new Activity { Id = 22, Name = "Dahab Snorkeling", TripPackageId = 8              },
        new Activity { Id = 23, Name = "Blue Hole Diving", TripPackageId = 8                 },
        new Activity { Id = 24, Name = "Desert Jeep Tour", TripPackageId = 8                  },

        new Activity { Id = 25, Name = "Sharm El-Sheikh Boat Trip", TripPackageId = 9     },
        new Activity { Id = 26, Name = "Ras Mohammed Snorkel", TripPackageId = 9          },
        new Activity { Id = 27, Name = "Old Market Visit", TripPackageId = 9              },

        new Activity { Id = 28, Name = "Hurghada Glass Boat Tour", TripPackageId = 10     },
        new Activity { Id = 29, Name = "Desert Quad Biking", TripPackageId = 10           },
        new Activity { Id = 30, Name = "Giftun Island Visit", TripPackageId = 10          },

        new Activity { Id = 31, Name = "Cairo Walking Tour", TripPackageId = 11 },
        new Activity { Id = 32, Name = "Khan el-Khalili Shopping", TripPackageId = 11},
        new Activity { Id = 33, Name = "Dinner on Nile Cruise", TripPackageId = 11   },

        new Activity { Id = 34, Name = "Fayoum Wadi El Rayan Tour", TripPackageId = 12},
        new Activity { Id = 35, Name = "Magic Lake Visit", TripPackageId = 12    },
        new Activity { Id = 36, Name = "Tunis Village Pottery Workshop", TripPackageId =12 }
            };
        }
    }
    }
