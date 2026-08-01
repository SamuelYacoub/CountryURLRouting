namespace CountryURLRouting
{
    public class Program
    {
        public static void Main(string[] args)


        {

            Dictionary<int, string> Countries = new() {
                { 1,"United States"},
                {2,"Canada" },
                { 3,"United Kingdom"},
                {4,"India" },
                { 5,"Japan"}


            };
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.MapGet("/countries", async(HttpContext context) =>
            {
                foreach (var item in Countries) {

                    await context.Response.WriteAsync(item.Key +", "+item.Value +"\n");
                
                
                }
            });
            app.MapGet("/countries/{CountryID:int}", async (HttpContext context) =>
            {

                if (context.Request.RouteValues.ContainsKey("CountryID"))
                {

                    int CountryID = Convert.ToInt32(context.Request.RouteValues["CountryID"]);

                    if ((CountryID > 5 && CountryID < 101) || CountryID < 1)
                    {

                        context.Response.StatusCode = 404;
                        await context.Response.WriteAsync("NO Country");
                    }
                    else if (CountryID >= 101) {


                        context.Response.StatusCode = 400;
                        await context.Response.WriteAsync("The CountrylD should be between 1 and 100");


                    }
                    else
                        await context.Response.WriteAsync(Countries[CountryID]);

                }
                else
                    await context.Response.WriteAsync("the request path is wrong");

            });

            app.Run();
        }
    }
}
