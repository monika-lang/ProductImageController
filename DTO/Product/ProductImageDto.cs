using System;

namespace p48_lessons_asp.DTO.Product;

public class ProductImageDto
{
    public Guid Id {get;set;}
    public string ProductName {get;set;} = string.Empty;
    public string Url{get;set;} = string.Empty;
    public int Order{get;set;}
    public DateTime CreatedAt{get;set;}
}
