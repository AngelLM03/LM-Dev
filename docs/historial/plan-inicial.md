# Plan inicial (cerrado)

> Referencia histórica. Este plan dejó de usarse el 30 de diciembre de 2026. Los responsables marcados como Codex ya no aplican. El seguimiento vigente está enlazado en el README.

- [x] 1. Inicio · Acordar el piloto (Ángel) — Proyecto personal nuevo y API de tareas .NET con datos ficticios. Elegido en el chat.
- [x] 2. Inicio · Verificar el entorno (Codex) — Git 2.51, SDK .NET 10.0.103 y repositorio LM-Dev inicializado en main.
- [x] 3. Inicio · Preparar historia y reglas (Codex) — Consultar HU-01.md y AGENTS.md en el repositorio.
- [ ] 4. Inicio · Aprobar HU-01 y el alcance local (Ángel) — Registrar la decisión sobre contrato, pruebas y límites antes de escribir la API.
- [ ] 5. Piloto local · Crear rama y solución (Codex) — En feature/hu-01 crear API y proyecto de pruebas. Compilar desde cero.
- [ ] 6. Piloto local · Escribir pruebas de aceptación (Codex) — Verificar alta, consulta, validación, aislamiento y recurso inexistente. Registrar fallos iniciales.
- [ ] 7. Piloto local · Implementar la historia (Codex) — Implementar los dos endpoints con almacenamiento en memoria. Sin infraestructura externa.
- [ ] 8. Piloto local · Comprobar el resultado (Codex) — Ejecutar compilación, pruebas y ejemplos HTTP. Adjuntar resultados, diff y riesgos.
- [ ] 9. Piloto local · Aceptar la demostración (Ángel) — Revisar ejemplos y cambios. Devolver observaciones o aceptar el candidato sin fusionarlo.
- [ ] 10. GitHub · Conectar el repositorio privado (Ángel + Codex) — Confirmar cuenta, nombre, visibilidad y autorización de publicación. Comprobar acceso limitado al repositorio.
- [ ] 11. GitHub · Migrar el seguimiento (Codex) — Crear issues con criterios y enlazarlos a Projects. Verificar conteo y retirar el tablero local como fuente activa.
- [ ] 12. GitHub · Configurar y probar controles (Ángel + Codex) — Verificar plan, permisos e identidades. Impedir que el ejecutor integre en main. Si no se puede garantizar, mantener el agente local.
- [ ] 13. GitHub · Automatizar compilación y pruebas (Codex) — Configurar Actions sin permisos de escritura. Una prueba rota debe bloquear la integración.
- [ ] 14. GitHub · Abrir y revisar el primer PR (Ángel + Codex) — Vincular HU-01, comparar el cambio probado y obtener decisión humana sobre ese commit. Integración manual.
- [ ] 15. Automatización · Formalizar habilidades (Codex) — Versionar instrucciones para análisis, desarrollo y QA con entradas, salidas y un ejemplo aceptado por función.
- [ ] 16. Automatización · Diseñar el controlador de estados (Codex) — Definir eventos, identidad del aprobador, versión aprobada y transiciones permitidas. Un cambio de alcance invalida la aprobación.
- [ ] 17. Automatización · Aislar cada ejecución (Codex) — Un entorno temporal por tarea, sin secretos ni acceso a producción. Limitar tiempo, gasto y reintentos.
- [ ] 18. Automatización · Conectar el ejecutor (Codex) — Elegir motor y presupuesto con Ángel. Ejecutar una tarea autorizada y devolver un PR en borrador. Un evento duplicado no crea otro PR.
- [ ] 19. Automatización · Probar rechazos y recuperación (Ángel + Codex) — Simular rechazo, pruebas fallidas, orden fuera de alcance y cancelación. Conservar bitácora sin datos sensibles.
- [ ] 20. Evaluación · Repetir con tres cambios (Ángel + Codex) — Medir tiempo humano, costo, defectos y correcciones por historia. Comparar con una tarea manual similar.
- [ ] 21. Evaluación · Decidir si ampliar (Ángel) — Exigir trazabilidad y cero integraciones sin autorización. Añadir especialistas solo donde haya fallos recurrentes.