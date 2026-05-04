Algoritmo Act2_Lecc9_inciso1
	Definir num Como Entero
	Escribir "===ACCESO A NIVEL 5==="
	Mientras num < 350 Hacer
		Escribir Sin Saltar "Cantidad de monedas del jugador:"
		Leer num
		Escribir "Tienes ", num, " monedas"
		Si num >= 350 Entonces
			Escribir "NIVEL DESBLOQUEADO!!!"
		SiNo
			Escribir "NO TIENES ACCESO, FALTAN MONEDAS!!!"
		Fin Si
	Fin Mientras
FinAlgoritmo
