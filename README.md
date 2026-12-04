# Práctica de Interfaces Multimodales: micrófono y cámara en Unity

![Demostración](./GIFs/1.gif)

El GIF muestra cómo se ve la imagen de la cámara en la pantalla de la escena. No se oye el micrófono porque el formato GIF no admite audio.

## Escena

Como no tenía la escena de los guerreros en el portátil, monté una escena sencilla con un cubo que se mueve con las flechas y un objetivo al que debe llegar. En la misma escena hay un espacio abierto con una pantalla central y dos altavoces.

Hice las pruebas en un portátil con Linux.

## Micrófono

Cuando el cubo alcanza el objetivo, se dispara un evento que reproduce uno de los sonidos de la carpeta de la práctica.

Al iniciar la escena, el micrófono empieza a grabar en bucle y el clip resultante se asigna al `AudioSource` de los altavoces. Al pulsar **R**, se reproduce lo que capta el micrófono. Al pulsar **P**, se detienen la grabación y la reproducción.

Tuve que indicar el micrófono por su nombre porque el dispositivo predeterminado no funcionaba bien en mi portátil.

## Cámara

Al iniciar la escena, el script `Webcam` usa la primera cámara que detecta Unity y muestra su nombre en la consola. La imagen se asigna a `mainTexture` en el material de la pantalla.

- **S**: inicia la cámara y muestra su imagen en la pantalla.
- **P**: detiene la cámara.
- **X**: guarda un fotograma como PNG en `Application.persistentDataPath`.

Las capturas se guardan como `1.png`, `2.png`, etc. El contador vuelve a empezar al reiniciar la escena, por lo que las capturas nuevas pueden sobrescribir las anteriores.
