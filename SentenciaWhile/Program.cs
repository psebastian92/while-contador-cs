// 1. Le pedimos al usuario que escriba la contraseña en la pantalla
Console.WriteLine("Ingrese su contraseña");

// 2. Guardamos lo que escribió el usuario y lo convertimos en un número entero
int contraseña = int.Parse(Console.ReadLine());

// 3. Creamos un contador de vidas o "intentos". El usuario empieza con 3 oportunidades
int intentos = 3;

// 4. ¡Aquí empieza el bucle! 
// Se va a repetir MIENTRAS la contraseña sea incorrecta Y todavía le queden intentos (vidas mayores a 0)
while (contraseña != 1992 && intentos > 0)
{
  // 5. Avisamos que falló y le mostramos cuántos intentos le quedan
  Console.WriteLine("Contraseña incorrecta 🤣🤣. Intente nuevamente😡 Intentos restantes: " + intentos);
  
  // 6. Le pedimos que vuelva a intentar y guardamos la nueva contraseña que escribió
  contraseña = int.Parse(Console.ReadLine());
  
  // 7. Le restamos una vida (un intento menos) por haber fallado
  intentos--;
}

// 8. Cuando el bucle termina, revisamos por qué terminó.
// ¿Logró adivinar la contraseña correcta?
if (contraseña == 1992)
{
  // 9. Si la contraseña es 1992, ¡felicidades, entraste al sistema!
  Console.WriteLine("Ingreso exitoso");
}
else
{
  // 10. Si no es la correcta, significa que se quedó sin vidas (intentos = 0) y pierde
  Console.WriteLine("Te quedaste sin intentos");
}
