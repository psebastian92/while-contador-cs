
   // 1. Empezamos en la medición número 1
        int contador = 1;

        // 2. El bucle se repite mientras el contador no pase de 3
        while (contador <= 3)
        {
            // 3. Mostramos la temperatura en la pantalla
            Console.WriteLine("Midiendo temperatura... ¡Hace 24°C!");

            // 4. El programa se frena por 2 segundos antes de seguir
            Thread.Sleep(2000);

            // 5. Sumamos 1 al contador para pasar a la siguiente medición
            contador++;
        }

        // 6. Mensaje final cuando termina de contar
        Console.WriteLine("Fin del monitoreo.");