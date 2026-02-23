using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using UserManagementAPI.Models;
using System;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// had to add this so swagger works lol
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // ui for testing my api
}

//app.UseHttpsRedirection(); // commenting out cause it messes up my local test sometimes

// MY CUSTOM MIDDLEWARES

// 1. catch errors
app.Use(async (context, next) =>
{
    try
    {
        await next.Invoke();
    }
    catch (Exception ex)
    {
        // print error so I can see it in terminal
        Console.WriteLine("OMG ERROR HAPPENED: " + ex.Message);
        Console.WriteLine(ex.StackTrace); // added stack trace to find bugs
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("{ \"error\": \"Internal server error man. Try again later.\" }");
    }
});

// 2. check login token
app.Use(async (context, next) =>
{
    var authHeader = context.Request.Headers["Authorization"].ToString();
    // Console.WriteLine("Auth header is: " + authHeader); // uncomment if auth is broken
    
    // check if it matches my secret token string
    if (string.IsNullOrEmpty(authHeader) || authHeader != "Bearer supersecrettokenishere")
    {
        Console.WriteLine("Bad token! someone is trying to hack us maybe? token: " + authHeader);
        context.Response.StatusCode = 401; // 401 is unauthorized i think
        await context.Response.WriteAsync("Unauthorized bro. You need a token.");
        return; // DONT GO TO NEXT
    }
    
    await next.Invoke(); 
});

// 3. logger thing
app.Use(async (context, next) =>
{
    Console.WriteLine("=> REQUEST: " + context.Request.Method + " " + context.Request.Path);
    await next.Invoke();
    Console.WriteLine("<= RESPONSE: " + context.Response.StatusCode);
});


// THE ACTUAL API ENDPOINTS

// my fake database for now since we don't have sql yet... will add database later
List<User> myUsers = new List<User>();
int nextId = 1;

// get everyone
app.MapGet("/users", () =>
{
    // Console.WriteLine("getting all users");
    return Results.Ok(myUsers);
});

// get just one guy
app.MapGet("/users/{id}", (int id) =>
{
    var u = myUsers.FirstOrDefault(x => x.Id == id);
    if (u == null)
    {
        return Results.NotFound("user not found :(");
    }
    return Results.Ok(u);
});

// create a new user
app.MapPost("/users", (User newUser) =>
{
    // validate stuff
    if (string.IsNullOrEmpty(newUser.Name)) {
        return Results.BadRequest("yo name is empty!");
    }
    if (string.IsNullOrEmpty(newUser.Email)) {
        return Results.BadRequest("yo email is empty!");
    }
    
    // copy pasted this regex from stackoverflow to check email
    if (!Regex.IsMatch(newUser.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) {
        return Results.BadRequest("bad email format.");
    }

    newUser.Id = nextId; // set id manually cause no database
    nextId = nextId + 1; 
    
    myUsers.Add(newUser);
    return Results.Created($"/users/{newUser.Id}", newUser);
});

// update user
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    // validate again
    if (string.IsNullOrEmpty(updatedUser.Name)) {
        return Results.BadRequest("name is empty!");
    }
    if (string.IsNullOrEmpty(updatedUser.Email)) {
        return Results.BadRequest("email is empty!");
    }

    // find user first
    var u = myUsers.FirstOrDefault(x => x.Id == id);
    if (u == null)
    {
        return Results.NotFound("user not found unable to update");
    }

    // change properties 
    u.Name = updatedUser.Name;
    u.Email = updatedUser.Email;
    u.Department = updatedUser.Department;

    return Results.Ok(u);
});

// delete user
app.MapDelete("/users/{id}", (int id) =>
{
    var u = myUsers.FirstOrDefault(x => x.Id == id);
    if (u == null)
    {
        return Results.NotFound("cant delete because user not found");
    }
    
    myUsers.Remove(u);
    return Results.Ok("deleted user!");
});

// test route so I can see if error middleware works 
app.MapGet("/boom", () => 
{
    throw new Exception("I broke something on purpose lol");
});

app.Run();
