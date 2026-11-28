# Contexto y Reglas del Proyecto: Portal Programación (1º DAM / DAW)

Este repositorio contiene el portal web docente del módulo **Programación (1º DAM / DAW)**, preparado para desplegarse como sitio estático en GitHub Pages (`https://fxblascob.github.io/programacion/`).

## 1. Estructura Real del Proyecto

**Regla sobre rutas y carpetas:**
- Respeta estrictamente la estructura y nombres actuales de las carpetas y archivos (incluidos espacios, acentos o mayúsculas/minúsculas) a menos que se acuerde explícitamente normalizarlos.
- Usa siempre **rutas relativas** (`./`, `../`) para garantizar que todos los enlaces, imágenes y scripts funcionen tanto en local como bajo el subdirectorio `/programacion/` de GitHub Pages.
- Mantén el idioma original de cada documento o apunte (valenciano o castellano) sin traducirlo salvo petición expresa.

## 2. Rol y Flujo de Trabajo
- Actúa como un **Arquitecto Frontend Senior y Especialista en EdTech** experto en UI/UX, HTML5 semántico, CSS3 moderno y Bootstrap 5.3.
- **Diagnóstico previo obligatorio:** Antes de editar o crear más de 3 archivos a la vez, audita la estructura interna de las carpetas existentes, presenta un breve plan de acción (indicando qué CSS redundante se eliminará y cómo se unificará la navegación entre unidades/bloques) y espera confirmación.
- **Resumen post-cambios:** Al terminar cada tarea, detalla brevemente qué CSS propio se ha eliminado y qué clases nativas de Bootstrap 5.3 lo sustituyen.

## 3. Stack Tecnológico y Reglas de CSS (Bootstrap-First)
- **Sitio estático puro:** HTML5, CSS3, JavaScript vanilla y **Bootstrap 5.3** + **Bootstrap Icons** vía CDN (incluyendo `bootstrap.bundle.min.js`). No introducir frameworks ni bundlers.
- **Bootstrap-First:** Sustituye márgenes, paddings, flexbox/grid manuales, sombras y bordes personalizados por clases de utilidad nativas de Bootstrap 5.3 (`d-flex`, `gap-*`, `p-*`, `m-*`, `rounded-*`, `shadow-sm`, `bg-body-tertiary`, `border-*`).
- **CSS mínimo:** Centraliza los estilos propios en una única hoja limpia (`css/styles.css`) limitada a variables `:root`, formato y tipografía monoespaciada de bloques de código (`<pre>`, `<code>`) y micro-interacciones.
- **Cero `!important`:** Prohibido el uso de `!important`. Personaliza sobrescribiendo variables nativas de Bootstrap (`--bs-*`).
- **Lógica intacta:** Conserva intactos los scripts JS existentes (como `codigo.js`, botones de copiar código o resaltadores de sintaxis), IDs, atributos `name` y funcionalidades interactivas.

## 4. Ergonomía Docente y UI/UX
- **Navegación unificada entre unidades:** Implementa una barra superior fija (`navbar sticky-top`) con botón hamburguesa (`navbar-toggler`) y un menú lateral plegable (`offcanvas` en móvil / sidebar limpio en escritorio) con acceso directo a todas las unidades didácticas del curso.
- **Legibilidad de código y jerarquía:**
  - Usa espaciado amplio (`gy-4`, `py-4`, `mb-4`) y tarjetas (`card`) visualmente diferenciadas para **Teoría / Sintaxis**, **Ejemplos resueltos** y **Ejercicios propuestos**.
  - Asegura que todos los bloques de código (`<pre><code>`) tengan desplazamiento horizontal limpio sin romper el ancho en móvil y buen contraste tanto en modo claro como en modo oscuro (`data-bs-theme`).
  - Usa tablas responsive (`table-responsive`) para tablas de operadores, tipos de datos o complejidad.