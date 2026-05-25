using System.Diagnostics.Metrics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



//Recuerden que nosotros desde el back tenemos un endpoint que retorna el JWT para autorizar las transacciones. Sugiero que este token lo guarden mientras tanto en variables de session para que lo puedan obtener facilmente para los demás endpoints que deban cosumir:

 

//Setear SessionStorage:

 

// Ejemplo después de hacer login, cambien el atributo de token por el que tengan de retorno
//const token = response.data.token;

// Guardar en sessionStorage
//sessionStorage.setItem("authTokenJWT", token);



//Obtener token:

 

//const token = sessionStorage.getItem("authTokenJWT");

// Esta variable es la que envían en el fetch, recuerden adicionar a esta la palabra 'bearer'

//console.log(token);



//Remover el token al hacer LogOut

 

//sessionStorage.removeItem("authTokenJWT");



//Consumir Endpoint con Autorización:

 

//const token = sessionStorage.getItem("authTokenJWT");



//fetch("https://localhost:7142/api/clients", {
//method: "GET",
  //headers:
    //{
   // Authorization: `Bearer ${ token}`
 // }
//});