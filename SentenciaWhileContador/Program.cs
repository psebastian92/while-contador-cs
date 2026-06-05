
   // 1. Empezamos con el contador = 30
        int contador = 30;

        // 2. El bucle se repite mientras el contador no pase de 40
        while (contador <= 40)
        {
            // 3. Mostramos la temperatura en la pantalla
            Console.WriteLine("Midiendo temperatura... ¡Hace "+contador + "°C!");

            // 4. El programa se frena por 2 segundos antes de seguir
            Thread.Sleep(2000); // 2000ms = 2s

            // 5. Sumamos 1 al contador para pasar a la siguiente medición
            contador++;
        }

        // 6. Mensaje final cuando termina de contar
        Console.WriteLine("Fin del monitoreo.");