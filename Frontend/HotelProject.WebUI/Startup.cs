using FluentValidation.AspNetCore;
using HotelProject.DataAccessLayer.Concrete;
using HotelProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FluentValidation;
using HotelProject.WebUI.Dtos.GuestDtos;
using HotelProject.WebUI.ValidationRules.GuestValidationRules;
using HotelProject.WebUI.Dtos.AboutDtos;
using HotelProject.WebUI.ValidationRules.AboutValidationRules;

namespace HotelProject.WebUI
{
	public class Startup
	{
		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public IConfiguration Configuration { get; }

		// This method gets called by the runtime. Use this method to add services to the container.
		public void ConfigureServices(IServiceCollection services)
		{
			services.AddDbContext<HotelProjectContext>();
			services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<HotelProjectContext>();
			services.AddHttpClient();

			services.AddControllersWithViews()
				.AddFluentValidation(fv =>
				{
					fv.RegisterValidatorsFromAssemblyContaining<Startup>();
				});
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
		{
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}
			else
			{
				app.UseExceptionHandler("/Home/Error");
			}
			app.UseStaticFiles();

			app.UseRouting();

			app.UseAuthorization();

			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllerRoute(
					name: "default",
					pattern: "{controller=Default}/{action=Index}/{id?}");
			});
		}
	}
}
