internal class Program
{
    private static void Main(string[] args)
    {
        // See https://aka.ms/new-co nsole-template for more information
        Console.WriteLine("Hello, World!");
        //practico n. 1
        //ejrcicio 1 : negativo,positivo o cero
        Console.WriteLine("ingrese un numero");
        int N = 0;
        if (N > 0)
        {
            Console.WriteLine("El numero es Positivo");
        }
        else if (N < 0)
        {
            Console.WriteLine("El numero es negativo");
        }
        else
        {
            Console.WriteLine("El numero el cero");
        }
        // ejerrcicio 2:comparacion de 3 numeros
        int num1 = 0;
        int num2 = 20;
        int num3 = 9;
        if (num1 > num2 && num1 > num3)
        {
            Console.WriteLine("El mayor es :" + num1);
        }
        else if (num2 > num1 && num2 > num3)
        {
            Console.WriteLine("El mayor es :" + num2);
        }
        else
        {
            Console.WriteLine("El mayor es :" + num3);
        }
        int num4 = 25;
        int num5 = 32;
        int num6 = 15;
        if (num4 < num5 && num4 < num6)
        {
            Console.WriteLine("El menor es :" + num4);
        }
        else if (num5 < num4 && num5 < num6)
        {
            Console.WriteLine("El menor es :" + num5);
        }
        else
        {
            Console.WriteLine("El menor es :" + num6);
        }
        // Eejercicio 3:multiplo de un numero
        int numeroA = 15;
        int numeroB = 5;
        if (numeroA % numeroB == 0)
        {
            Console.WriteLine(numeroA + "es multiplo de " + numeroB);
        }
        else
        {
            Console.WriteLine(numeroA + " no es multiplo de " + numeroB);
        }


        // Ejercicio 4 : Descuento en tienda 
        double precio = 2000;
        if (precio > 1000)
        {
            double descuento = precio * 0.10;
            double precioFinal = precio - descuento;
            Console.WriteLine($"Precio original: ${precio}");
            Console.WriteLine($"Descuento aplicado: $ {descuento}");
            Console.WriteLine($"El precio final con descuento es: ${precioFinal}");
        }
        else
        {
            Console.WriteLine($"El precio final es: ${precio}");
        }
        // Ejercicio 5: conversion de tipo :pedir  un numero decimal y convertilo a entero (usando conversion explicita), mostrar ambos valores y comentar la diferencia
        Console.WriteLine("Ingrese un numero decimal");
        double numeroDecimal = 45.67;
        int numeroEntero = (int)numeroDecimal;
        Console.WriteLine("Ingrese un numero decimal: " + numeroDecimal);
        Console.WriteLine("El numero convertido a entero es: " + numeroEntero);
        Console.WriteLine("El numero decimal original es: " + numeroDecimal);
        //Ejercicio 6 : clasificacion  de edades:
        Console.WriteLine("Ingrese su edad:");
        int edad = 30;                          
        if (edad >= 12)
        {
            Console.WriteLine("Niño");
        }
        else if (edad >= 19)
        {
            Console.WriteLine("Adolescente");
        }
        else if (edad >= 64)
        {
            Console.WriteLine("Adulto");
        }
        else if (edad >= 65)
        {
            Console.WriteLine("Adulto mayor");
        }
        else
        {
            Console.WriteLine("Edad no válida");
        }
        // Ejercicio 7: : Numero dentro del rango
                Console.WriteLine("Ingrese un numero entre 1 y 100:");
        int numero = 50;
        if (numero >= 1 && numero <= 100)
        {
            Console.WriteLine("El numero " + numero + " esta dentro del rango.");
        }
        else
        {
            Console.WriteLine("El numero " + numero + " esta fuera del rango.");
        }
        // ejercicio 8: operador ternario: pedir un numero y mostrar si es par o impar usando operador ternario 
        Console.WriteLine("Ingrese un numero:");
        int numeroTernario = 8;
        string resultado = (numeroTernario % 2 == 0) ? "El numero es par" : "El numero es impar";
        Console.WriteLine(resultado);
        //Ejercicio 9 

    }



}