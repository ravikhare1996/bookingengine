// Add this if not already present
builder.Services.AddLogging();
builder.Services.AddScoped<ICouponValidationService, CouponValidationService>();
builder.Services.AddScoped<HotelAvailabilityService>();
builder.Services.AddScoped<HotelPreBookService>();