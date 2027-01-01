# MessageBox

MessageBox es una biblioteca para ASP.NET Web Forms escrita en Visual Basic .NET. Proporciona un control reutilizable que muestra mensajes de alerta y confirmación mediante JavaScript y permite controlar la respuesta del usuario desde el servidor.

## Características

- Muestra mensajes simples con `alert`.
- Muestra diálogos de confirmación con `confirm`.
- Ejecuta acciones de postback cuando el usuario elige Sí o No.
- Permite identificar cada confirmación mediante una clave.
- Incluye una aplicación de ejemplo para probar el control.

## Requisitos

- .NET SDK compatible con compilación de proyectos `net48`.
- .NET Framework 4.8 o Mono para ejecutar la aplicación Web Forms.
- Docker, opcional, para ejecutar el ejemplo en un contenedor.

## Compilar

Desde la raíz del repositorio:

```bash
dotnet build test/MsgBoxTest/MsgBoxTest.vbproj --configuration Release
```

La biblioteca se encuentra en `src/MsgBox/MsgBox.vbproj` y el proyecto de prueba en `test/MsgBoxTest/MsgBoxTest.vbproj`.

## Ejecutar con Docker

Construye la imagen desde la raíz del repositorio:

```bash
docker build -f test/MsgBoxTest/Dockerfile -t messagebox-test .
```

Inicia el contenedor:

```bash
docker run --rm -p 8080:8080 messagebox-test
```

Abre `http://localhost:8080` en el navegador.

## Uso

Registra el control y agrega una instancia a la página ASP.NET:

```aspnet
<%@ Register Assembly="MsgBox" Namespace="MsgBox" TagPrefix="msg" %>

<msg:MsgBox ID="MsgBox1" runat="server" />
```

### Mostrar un mensaje

```vb
MsgBox1.ShowMessage("Operación completada.")
```

### Mostrar una confirmación

```vb
MsgBox1.ShowConfirmation(
    "¿Desea continuar?",
    "operacion",
    True,
    True
)
```

Los parámetros son:

1. Texto del mensaje.
2. Clave que identifica la respuesta.
3. Indica si se realiza postback al elegir Sí.
4. Indica si se realiza postback al elegir No.

### Manejar las respuestas

```vb
Protected Sub MsgBox1_YesChoosed(sender As Object, key As String) _
    Handles MsgBox1.YesChoosed
    ' Respuesta Sí
End Sub

Protected Sub MsgBox1_NoChoosed(sender As Object, key As String) _
    Handles MsgBox1.NoChoosed
    ' Respuesta No
End Sub
```

## Estructura del repositorio

```text
src/MsgBox/       Biblioteca del control MessageBox
test/MsgBoxTest/  Aplicación Web Forms de ejemplo
README.md         Documentación del proyecto
```

## Proyecto de ejemplo

La página `test/MsgBoxTest/Default.aspx` incluye botones para:

- Mostrar una alerta.
- Mostrar una confirmación.
- Presentar el resultado seleccionado en la página.
