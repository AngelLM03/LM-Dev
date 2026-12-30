# LM Dev · Desarrollo supervisado

Objetivo del piloto: convertir una historia aprobada en un cambio pequeño, probado y revisable. La API de tareas es el producto de prueba. El flujo reutilizable es la plataforma que queremos validar.

1. Leer HU-01.md y AGENTS.md. Registrar la aprobación explícita de Ángel en la conversación o issue.
2. Trabajar en una rama aislada. Reunir pruebas y cambios para revisión.
3. Pasar a GitHub privado solo con autorización. Migrar PLAN.md a Issues y Projects una vez. Mantener una fuente de seguimiento.
4. Automatizar el paso de tarea autorizada a PR en borrador después de comprobar controles.

El primer ciclo se inicia manualmente desde el chat. No hay servicio en segundo plano. El tablero registra progreso y no concede permisos.

## Arquitectura prevista

El controlador valida el estado, la identidad y la versión del alcance. Un ejecutor temporal recibe la historia, las rutas autorizadas y las instrucciones del rol. El agente propone código. CI verifica el resultado y una persona decide la integración. Registrar por ejecución la tarea, revisión de entrada, commit de salida, pruebas, duración, costo y decisión.

Ante rechazo, volver a revisión del plan o del código según corresponda. Ante ambigüedad o falta de permisos, detener la ejecución. Si el cambio ya se integró, proponer una reversión por PR y repetir las pruebas.