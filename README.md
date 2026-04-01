# Contexto:

Imagina que formas parte de un equipo de desarrollo encargado de crear InventoryHub, un sistema de gestión de inventario para una pequeña empresa. La aplicación debe permitir a los usuarios ver los detalles del producto desde una API de back-end. Tu objetivo es crear la integración entre el front-end (Blazor) y el back-end (Minimal API).

En esta actividad, utilizarás Microsoft Copilot para generar y perfeccionar el código de integración que garantiza una comunicación perfecta entre los dos componentes.

Esta es la primera de las cuatro actividades que forman la aplicación InventoryHub. El código de integración que cree aquí formará la base para la depuración y la optimización del rendimiento en actividades posteriores.

# **Instrucciones de la actividad**

## **Paso 1: Configurar el código de aplicación base proporcionado**

### **Cree sus aplicaciones y un archivo de solución**

1. Busque una carpeta raíz en la que desee crear su aplicación.  
2. Cree su carpeta de aplicaciones y muévase a ella con los siguientes comandos: **mkdir FullStackAppcd FullStackApp**  
3. Crea tus aplicaciones Cliente y Servidor con los siguientes comandos: **dotnet new blazorwasm \-n ClientAppdotnet new webapi \-n ServerApp**  
4. Crea una solución y añade tus aplicaciones a ella con los siguientes comandos: **dotnet new sln \-n FullStackSolutiondotnet sln add ClientApp ServerApp**  
5. Sustituye el código del **Program.cs** **de la ServerApp** por este código de inicio:

**Mínimo API Back-End (ServerApp.cs):**

**var builder \= WebApplication.CreateBuilder(args);**

**var app \= builder.Build();**

**app.MapGet("/api/products", () \=\>**

**{**

**return new\[\]**

**{**

**new { Id \= 1, Nombre \= "Portátil", Precio \= 1200.50, Stock \= 25 },**

**new { Id \= 2, Nombre \= "Auriculares", Precio \= 50.00, Stock \= 100 }**

**};**

**});**

**app.Run();**

### **Abra y ejecute sus aplicaciones**

1. Abra dos nuevas ventanas de terminal en VS Code.  
2. En la primera ventana de terminal, use **cd ClientApp** para ir al directorio de su aplicación cliente.  
3. En la segunda ventana de terminal, usa **cd ServerApp** para moverte al directorio de tu aplicación de servidor.  
4. Ejecute los proyectos **Blazor ClientApp** y **ServerApp** utilizando dotnet run en cada ventana de terminal.  
5. Abre la ClientApp (front-end) en tu navegador. Observe que los datos no se muestran porque el código de integración aún no se ha implementado.  
6. Abra la ServerApp (back-end) en su navegador y vaya a **http://localhost:\[número de puerto\]/api/products**. Observe que la API devuelve la información de los productos en formato JSON.

## **Paso 2: Generar el código de integración utilizando Copilot**

Debe obtener los datos de los productos de la API de back-end y mostrarlos en el front-end. Empiece por crear un nuevo componente Blazor para la lista de productos.

1. En el proyecto front-end, cree un archivo llamado **FetchProducts.razor** y añada el siguiente código de inicio:

@página "/fetchproducts"

\<h3\>Lista de productos\</h3\>

\<ul\>  
@if (productos \!= null)  
{  
foreach (var product in products  
{  
\<li\>@producto.Nombre \- $@producto.Precio\</li\>  
}  
}  
else  
{  
\<li\>Cargando...\</li\>  
}

\</ul\>

@code {  
private Producto\[\]? productos;  
protected override async Task OnInitializedAsync()  
{  
// La lógica de llamada a la API irá aquí

}

public class Producto  
{  
public int Id { get; set; }  
public string Nombre { get; set; }  
public double Precio { get; set; }  
public int Stock { get; set; }  
}

}

2\. Utilice Microsoft Copilot para generar la lógica de llamada a la API dentro del método **OnInitializedAsync**:

* Utilice **HttpClient** para llamar al endpoint **/api/products**.  
* Deserialice la respuesta JSON en la clase **Product**.

## **Paso 3: Perfeccionar y probar el código de integración**

1. Perfeccione la lógica de llamada a la API con Copilot para:  
   * Añadir gestión de errores para respuestas de API no válidas o tiempos de espera.  
   * Asegurarse de que el código se adhiere a las mejores prácticas de legibilidad y mantenimiento.  
2. Ejecute los proyectos front-end y back-end para probar la integración:  
   * Verificar que los datos del producto aparecen en el navegador.

## **Paso 4: Guarde su trabajo**

Al final de esta actividad, habrá generado y perfeccionado el código de integración que recupera correctamente los datos del producto de la API de Minimal y los muestra en el front-end de Blazor.

Guarde su trabajo para utilizarlo en actividades posteriores. Este trabajo se ampliará en la Actividad 2, donde depurarás y resolverás problemas de integración.

Tras implementar el código de integración inicial para InventoryHub, han surgido problemas. Los usuarios informan de que la lista de productos no se muestra correctamente debido a errores como rutas API incorrectas, restricciones CORS y respuestas JSON mal formadas. Su tarea es depurar y resolver estos problemas utilizando Microsoft Copilot.

Esta es la segunda de las cuatro actividades del proyecto. Depurar el código de integración aquí asegura una base estable para la estructuración JSON en la siguiente actividad.

## **Paso 1: Revise el escenario**

Usted es el desarrollador principal de **InventoryHub**, encargado de resolver los siguientes problemas en la integración:

1. **Ruta API incorrecta**: El front-end está llamando a **/api/products**, pero el endpoint del back-end se ha actualizado a **/api/productlist**.  
2. **Errores CORS**: Las restricciones de seguridad impiden que el front-end acceda a la API del back-end.  
3. **JSON malformado**: Un desarrollador del back-end ha modificado accidentalmente la estructura de respuesta de la API, rompiendo la visualización del front-end.

Su objetivo es depurar y resolver estos problemas para restaurar la funcionalidad.

## **Paso 2: Depure los problemas de integración con Copilot**

1. **Arregle la ruta de la API**:  
   1. Utilice Copilot para actualizar la llamada a la API en **FetchProducts.razor** para que coincida con la ruta actualizada del back-end (**/api/productlist**).  
2. **Resuelva los errores CORS**:

Añada la siguiente configuración CORS al Program.cs de la API mínima utilizando Copilot:

app.UseCors(policy \=\>  
policy.AllowAnyOrigin()  
allowAnyMethod()

1. allowAnyHeader());  
   2. Prueba la aplicación para asegurarte de que el front-end puede acceder correctamente al back-end.  
3. **Gestión de JSON malformado:**  
   1. Utilice Copilot para implementar la gestión de errores para la deserialización JSON en el front-end.

Añade un bloque try-catch en el método OnInitializedAsync para gestionar respuestas JSON no válidas:

**try**  
**{**  
    **var response \= await HttpClient.GetAsync("/api/productlist");**  
    **response.EnsureSuccessStatusCode();**  
    **var json \= await response.Content.ReadAsStringAsync();**  
    **products \= JsonSerializer.Deserialize\<Product\[\]\>(json);**  
**}**  
**catch (Exception ex)**  
**{**  
    **Console.WriteLine($"Error: {ex.Message}");**

2. **}**

## **Paso 3: Probar el código resuelto**

Ejecute la aplicación:

* Compruebe que la lista de productos se muestra correctamente en el front-end.  
* Asegúrese de que no se registran errores CORS o excepciones relacionadas con JSON en la consola del navegador.

## **Paso 4: Guarde su trabajo**

Al final de esta actividad, habrá depurado y resuelto problemas de integración, garantizando una comunicación fluida entre el front-end y el back-end.

Guarde su trabajo para utilizarlo en actividades posteriores. Este trabajo será ampliado en la Actividad 3, donde implementarás estructuras JSON.

El front-end de InventoryHub depende de respuestas JSON bien estructuradas de la API del back-end. Su tarea en esta actividad es asegurarse de que la API devuelva JSON con el formato adecuado que cumpla los requisitos de la aplicación. Utilizarás Microsoft Copilot para crear y validar estructuras JSON.

Esta es la tercera de las cuatro actividades del proyecto final. Optimizarás el rendimiento y consolidarás todo tu trabajo para completar el proyecto en la siguiente actividad.

## **Paso 1: Revisar el escenario**

El back-end de **InventoryHub** debe devolver los datos del producto en un formato JSON estandarizado. La respuesta debe incluir

* Detalles del producto como **id**, **name**, **price**, y **stock**.  
* Un objeto anidado **category** para cada producto.

## **Paso 2: Generar estructuras JSON utilizando Copilot**

En la API mínima, modifique el endpoint **/api/productlist** para incluir un objeto anidado **category**:

app.MapGet("/api/productlist", () \=\>  
{  
return new\[\]  
{  
nuevo  
{  
id \= 1,  
nombre \= "Portátil",  
precio \= 1200.50,  
stock \= 25,  
categoría \= new { Id \= 101, Nombre \= "Electrónica" }  
},  
nuevo  
{  
id \= 2,  
nombre \= "Auriculares",  
precio \= 50.00,  
stock \= 100,  
categoría \= nuevo { Id \= 102, Nombre \= "Accesorios" }  
}  
};

1. });  
2. Utilice Copilot para refinar y validar la estructura JSON y asegurarse de que cumple los estándares del sector.

## **Paso 3: Probar la respuesta JSON**

Utilice una herramienta como Postman para probar el endpoint **/api/productlist**. Confirme que:

* La respuesta JSON incluye los campos obligatorios (**id**, **name**, **price**, **stock**, y **category**).  
* La estructura es válida y está correctamente anidada.

## **Paso 4: Guarde su trabajo**

Al final de esta actividad, habrá implementado respuestas JSON bien estructuradas para la API back-end y verificado que son correctas.

Guarde su trabajo para la actividad final, en la que optimizará su código y escribirá una reflexión sobre el proceso de codificación con Copilot.

Para completar este proyecto, demostrarás tu capacidad para crear y optimizar una aplicación de pila completa, InventoryHub, utilizando Microsoft Copilot. El proyecto integra el trabajo realizado en las tres actividades anteriores y se centra en la creación de una comunicación fluida entre el front-end y el back-end, la resolución de problemas de integración, la estructuración de respuestas JSON y la optimización del rendimiento.

Esta es la última de las cuatro actividades del proyecto final. Después de esto, usted enviará su proyecto para su revisión y retroalimentación.

## **Paso 1: Revise sus actividades completadas**

Asegúrese de haber completado y guardado el trabajo de las siguientes actividades:

1. **Actividad 1**: Generación y perfeccionamiento del código de integración para una comunicación fluida entre el front-end y el back-end.  
2. **Actividad 2**: Depuración y resolución de problemas de integración.  
3. **Actividad 3**: Implementación de estructuras JSON para respuestas API en el back-end.

## **Paso 2: Consolidar el código en un único proyecto**

1. Combina el código de las tres actividades en una estructura de proyecto unificada:  
   * Incluya los proyectos front-end Blazor y back-end Minimal API.  
   * Asegúrese de que el front-end consume correctamente la respuesta JSON del back-end.  
   * Pruebe la integración a fondo para confirmar que los datos fluyen según lo previsto.  
2. Documente su código:  
   * Añade comentarios que expliquen cómo ha contribuido Copilot al proceso de desarrollo.  
   * Destaque las áreas específicas en las que Copilot mejoró la eficacia o sugirió optimizaciones.

## **Paso 3: Optimizar el rendimiento de la aplicación**

1. Utilice Copilot para:  
   * Identificar y reducir las llamadas redundantes a la API en el front-end.  
   * Implementar estrategias de almacenamiento en caché en el back-end para minimizar la carga del servidor.  
   * Refactorizar cualquier código repetitivo o ineficiente en ambos proyectos.  
2. Probar el código optimizado:  
   * Mida las mejoras de rendimiento utilizando herramientas de desarrollo del navegador o herramientas de creación de perfiles en Visual Studio Code.  
   * Confirme que las optimizaciones no introducen nuevos errores o regresiones.

## **Paso 4: Escriba su resumen reflexivo**

Incluya un resumen reflexivo en un archivo markdown (**REFLECTION.md**) o como parte del README de su proyecto:

1. Explique cómo Copilot le ayudó a generar código de integración, depurar problemas, estructurar respuestas JSON y optimizar el rendimiento.  
2. Destaque cualquier problema que haya encontrado y cómo Copilot le ha ayudado a superarlo.  
3. Comente lo que ha aprendido sobre el uso eficaz de Copilot en un contexto de desarrollo completo.

## **Paso 5: Guarde su trabajo**

Al final de este proyecto, tendrá:

* Una aplicación **InventoryHub** totalmente funcional y optimizada con comunicación front-end y back-end sin fisuras.  
* Código depurado y validado que sigue las mejores prácticas de integración y rendimiento.  
* Una comprensión reflexiva de cómo Microsoft Copilot puede ayudar en las tareas de desarrollo full-stack.

Guarde su trabajo. Para la presentación, deberás implementar tu proyecto completo en un repositorio de GitHub. Encontrarás instrucciones para este proceso en la próxima actividad de revisión por pares, durante la cual enviarás el proyecto para que lo revisen y te den su opinión.

