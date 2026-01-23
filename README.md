# Projet Réalité Virtuelle 
---
**Nom :** Eldis YMERAJ
---
**Numéro étudiant :** 22408331
---

## Travail réalisée

### 1. Création d'objets (Menu Gauche)
- Mise en place d'un menu pour faire apparaître des objets.
- Ajout de primitives (Cube, Sphère).
- Ajout de modèles 3D importés (Canapé).
- Activation de la **gravité** (Rigidbody) pour que les objets tombent au sol

### 2. Manipulation d'objets (Menu Droite)
- Système de sélection d'objets avec le Laser.
- Boutons :
  - **Rotation :** Faire tourner l'objet sur ses axes.
  - **Taille :** Agrandir ou rétrécir l'objet.
  - **Déplacement :** Ajuster la position (X, Y, Z).
  - **Suppression :** Bouton pour effacer l'objet sélectionné.
  - **Couleurs :** Changer la couleur de l'objet, rouge/bleu.

### 3. Configuration Technique (Unity 6)
- Configuration manuelle du **Ray Interactor** (Main Droite).
- **Gâchette (Trigger/T)** : Utilisé pour cliquer sur les boutons et interagir avec les menus (UI).
- **Grip (G)** : Utilisé pour attraper (Grab) les objets 3D et les déplacer dans l'espace.
- Configuration des Canvas en mode VR (`Tracked Device Graphic Raycaster`) pour qu'ils fonctionnent avec les manettes et non la souris.

### Note sur la taille du projet

J'ai retiré les dossiers temporaires (Library, Logs, Temp...) car le projet fait **2.4 Go** et dépasse la limite de 100 Mo depot sur ecampus car normalement Unity va recréer ces fichiers automatiquement quand le projet est lancé

**LANCEMENT :**
Comme les fichiers temporaires ont été effacés, Unity va ouvrir une **scène vide** ("Untitled") par défaut.
**Pour voir le projet, vous devez aller dans le dossier `Assets > Scenes` et ouvrir la scène.**


### Lien Github
[https://github.com/elymeraj/Housing_Project_vr]
