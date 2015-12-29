namespace Nancy.Asp.Net.Host.Tutorial
{
    public class ResourceModule : NancyModule
    {
        public ResourceModule()
            : base("/products")
        {
            //https://github.com/NancyFx/Nancy/wiki/Exploring%20the%20Nancy%20module
            // would capture routes to /products/list sent as a GET request
            Get["/list"] = parameters => { return "The list of products"; };
        }
    }
}