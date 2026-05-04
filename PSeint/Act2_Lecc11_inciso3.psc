Algoritmo Act2_Lecc11_inciso3
	Definir num, num2, num3 como Entero
	Escribir "===NUMEROS PRIMOS==="
	Escribir Sin Saltar "Escriba 2 numeros para ver cuales son multiplos de 4: "
	Leer num
	Leer num2
	Si num < num2 Entonces
		Para num = num Hasta num2 Hacer
			Si num mod 4 = 0 Entonces
				Escribir num
			Fin Si
		Fin Para
	Fin Si
	Si num2 < num Entonces
		Para num2 <- num2 Hasta num Hacer
			Si num2 mod 4 = 0 Entonces
				Escribir num2
			Fin Si
		Fin Para
	Fin Si
FinAlgoritmo
