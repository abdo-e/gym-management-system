using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Models;
using BCrypt.Net;

namespace GymManagement.Data
{
    /// <summary>
    /// Initializes the database with seed data for testing and initial setup.
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Seeds the database with initial data if empty.
        /// </summary>
        public static void Initialize(GymDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Seed default admin if no admins exist
            if (!context.Admins.Any())
            {
                SeedAdmins(context);
            }

            // Seed membership plans if none exist
            if (!context.MembershipPlans.Any())
            {
                SeedMembershipPlans(context);
            }

            // Seed sample members if none exist
            if (!context.Members.Any())
            {
                SeedMembers(context);
            }

            context.SaveChanges();
        }

        private static void SeedAdmins(GymDbContext context)
        {
            var admins = new Admin[]
            {
                new Admin
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    FullName = "System Administrator",
                    Role = AdminRoles.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new Admin
                {
                    Username = "staff",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"),
                    FullName = "Staff Member",
                    Role = AdminRoles.Staff,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            };

            context.Admins.AddRange(admins);
            context.SaveChanges();
        }

        private static void SeedMembershipPlans(GymDbContext context)
        {
            var plans = new MembershipPlan[]
            {
                new MembershipPlan
                {
                    Name = "Monthly Basic",
                    DurationDays = 30,
                    Price = 29.99m,
                    Description = "Basic monthly membership with gym access",
                    IsActive = true
                },
                new MembershipPlan
                {
                    Name = "Quarterly Standard",
                    DurationDays = 90,
                    Price = 79.99m,
                    Description = "3-month membership with gym access and group classes",
                    IsActive = true
                },
                new MembershipPlan
                {
                    Name = "Yearly Premium",
                    DurationDays = 365,
                    Price = 249.99m,
                    Description = "Full year access with all amenities and personal trainer sessions",
                    IsActive = true
                },
                new MembershipPlan
                {
                    Name = "Student Monthly",
                    DurationDays = 30,
                    Price = 19.99m,
                    Description = "Discounted monthly plan for students with valid ID",
                    IsActive = true
                },
                new MembershipPlan
                {
                    Name = "VIP Unlimited",
                    DurationDays = 365,
                    Price = 499.99m,
                    Description = "Premium unlimited access with personal locker, towel service, and priority booking",
                    IsActive = true
                },
                new MembershipPlan
                {
                    Name = "Weekly Trial",
                    DurationDays = 7,
                    Price = 9.99m,
                    Description = "One-week trial membership for new members",
                    IsActive = true
                }
            };

            context.MembershipPlans.AddRange(plans);
            context.SaveChanges();
        }

        private static void SeedMembers(GymDbContext context)
        {
            var plans = context.MembershipPlans.ToList();
            var random = new Random();

            var members = new Member[]
            {
                new Member
                {
                    FullName = "John Smith",
                    Age = 28,
                    Gender = "Male",
                    Phone = "555-0101",
                    Email = "john.smith@email.com",
                    MembershipPlanId = plans[2].Id, // Yearly Premium
                    StartDate = DateTime.Today.AddDays(-60),
                    EndDate = DateTime.Today.AddDays(305),
                    PaymentStatus = "Paid",
                    Notes = "Regular morning workout"
                },
                new Member
                {
                    FullName = "Sarah Johnson",
                    Age = 32,
                    Gender = "Female",
                    Phone = "555-0102",
                    Email = "sarah.j@email.com",
                    MembershipPlanId = plans[1].Id, // Quarterly Standard
                    StartDate = DateTime.Today.AddDays(-30),
                    EndDate = DateTime.Today.AddDays(60),
                    PaymentStatus = "Paid",
                    Notes = "Prefers evening classes"
                },
                new Member
                {
                    FullName = "Michael Brown",
                    Age = 25,
                    Gender = "Male",
                    Phone = "555-0103",
                    Email = "m.brown@email.com",
                    MembershipPlanId = plans[0].Id, // Monthly Basic
                    StartDate = DateTime.Today.AddDays(-25),
                    EndDate = DateTime.Today.AddDays(5),
                    PaymentStatus = "Paid",
                    Notes = "Expiring soon - contact for renewal"
                },
                new Member
                {
                    FullName = "Emily Davis",
                    Age = 22,
                    Gender = "Female",
                    Phone = "555-0104",
                    Email = "emily.d@email.com",
                    MembershipPlanId = plans[3].Id, // Student Monthly
                    StartDate = DateTime.Today.AddDays(-10),
                    EndDate = DateTime.Today.AddDays(20),
                    PaymentStatus = "Paid",
                    Notes = "University student - verified"
                },
                new Member
                {
                    FullName = "David Wilson",
                    Age = 45,
                    Gender = "Male",
                    Phone = "555-0105",
                    Email = "d.wilson@email.com",
                    MembershipPlanId = plans[4].Id, // VIP Unlimited
                    StartDate = DateTime.Today.AddDays(-100),
                    EndDate = DateTime.Today.AddDays(265),
                    PaymentStatus = "Paid",
                    Notes = "VIP member - locker #42"
                },
                new Member
                {
                    FullName = "Jessica Martinez",
                    Age = 29,
                    Gender = "Female",
                    Phone = "555-0106",
                    Email = "j.martinez@email.com",
                    MembershipPlanId = plans[0].Id, // Monthly Basic
                    StartDate = DateTime.Today.AddDays(-35),
                    EndDate = DateTime.Today.AddDays(-5),
                    PaymentStatus = "Expired",
                    Notes = "Membership expired - pending renewal"
                },
                new Member
                {
                    FullName = "Robert Taylor",
                    Age = 38,
                    Gender = "Male",
                    Phone = "555-0107",
                    Email = "r.taylor@email.com",
                    MembershipPlanId = plans[1].Id, // Quarterly Standard
                    StartDate = DateTime.Today.AddDays(-45),
                    EndDate = DateTime.Today.AddDays(45),
                    PaymentStatus = "Paid"
                },
                new Member
                {
                    FullName = "Amanda Lee",
                    Age = 26,
                    Gender = "Female",
                    Phone = "555-0108",
                    Email = "amanda.lee@email.com",
                    MembershipPlanId = plans[5].Id, // Weekly Trial
                    StartDate = DateTime.Today.AddDays(-3),
                    EndDate = DateTime.Today.AddDays(4),
                    PaymentStatus = "Paid",
                    Notes = "Trial member - follow up for conversion"
                }
            };

            context.Members.AddRange(members);
            context.SaveChanges();

            // Add sample payments for members
            SeedPayments(context, members);

            // Add sample attendance records
            SeedAttendance(context, members);
        }

        private static void SeedPayments(GymDbContext context, Member[] members)
        {
            var payments = new Payment[]
            {
                new Payment
                {
                    MemberId = members[0].Id,
                    Amount = 249.99m,
                    PaymentDate = DateTime.Today.AddDays(-60),
                    PaymentMethod = "Credit Card",
                    Notes = "Annual subscription"
                },
                new Payment
                {
                    MemberId = members[1].Id,
                    Amount = 79.99m,
                    PaymentDate = DateTime.Today.AddDays(-30),
                    PaymentMethod = "Debit Card"
                },
                new Payment
                {
                    MemberId = members[2].Id,
                    Amount = 29.99m,
                    PaymentDate = DateTime.Today.AddDays(-25),
                    PaymentMethod = "Cash"
                },
                new Payment
                {
                    MemberId = members[3].Id,
                    Amount = 19.99m,
                    PaymentDate = DateTime.Today.AddDays(-10),
                    PaymentMethod = "Student Discount",
                    Notes = "Student ID verified"
                },
                new Payment
                {
                    MemberId = members[4].Id,
                    Amount = 499.99m,
                    PaymentDate = DateTime.Today.AddDays(-100),
                    PaymentMethod = "Bank Transfer",
                    Notes = "VIP annual payment"
                }
            };

            context.Payments.AddRange(payments);
            context.SaveChanges();
        }

        private static void SeedAttendance(GymDbContext context, Member[] members)
        {
            var attendances = new List<Attendance>();
            var random = new Random(42);

            // Add attendance records for the past 7 days
            for (int dayOffset = 0; dayOffset < 7; dayOffset++)
            {
                var date = DateTime.Today.AddDays(-dayOffset);
                
                // Random selection of members attending each day
                foreach (var member in members.Where(m => m.PaymentStatus == "Paid"))
                {
                    // 70% chance of attendance
                    if (random.NextDouble() < 0.7)
                    {
                        var checkIn = date.AddHours(random.Next(6, 20)).AddMinutes(random.Next(0, 60));
                        attendances.Add(new Attendance
                        {
                            MemberId = member.Id,
                            CheckInTime = checkIn,
                            CheckOutTime = checkIn.AddMinutes(random.Next(30, 150))
                        });
                    }
                }
            }

            context.Attendances.AddRange(attendances);
            context.SaveChanges();
        }
    }
}
