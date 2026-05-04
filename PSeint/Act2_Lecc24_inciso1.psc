Algoritmo Act2_Lecc24_inciso1
	Definir numn, num2 Como Entero
	Escribir "===PRIMEROS 20 MULTIPLOS DE 4==="
	Escribir Sin Saltar "Ingrese el multiplo que desea saber:"
	Leer num2
	Para num = 1 Hasta 20 Con Paso 1 Hacer
		Si num mod num2 = 0 Entonces
			Escribir num
		Fin Si
	Fin Para
FinAlgoritmo
