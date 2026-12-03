Virtual Reality Application Report 

Cooking Simulator by A00331830 

Introduction 

For this project I developed a virtual reality cooking simulator using Unity 6.3 and the XR Interaction Toolkit. The objective of the application is for the player to prepare ingredients, cook a burger patty, assemble a burger and deliver the completed order to a serving station. 

I chose to develop a cooking simulator as it provided an opportunity to combine multiple VR interaction techniques within a single gameplay experience. My aim was to create an interactive and immersive environment with a clear objective, while demonstrating the technical skills developed throughout this module. 

The following sections discuss the implementation of the main gameplay systems and the technical challenges I encountered. 

VR Environment and Player Interaction 

The application takes place in a virtual kitchen containing a stove, a knife and cutting board, countertops and the serving station. 

I configured an XR Origin to provide the player with locomotion and controller based interactions. Both direct and ray interactors were implemented, allowing the player to interact with objects in the room, for example the knife. 

Ingredients, utensils and cooking equipment were configured using XR Grab Interactable components, Rigidbody components and colliders. This allowed objects to be picked up, moved and released in the environment. 

XR Socket Interactors were also implemented to provide more controlled object placement. Interaction layers were used to restrict which Ingredients could be accepted by individual sockets. This is particularly important during the burger assembly, as each ingredient needs to be positioned correctly. 

Cooking System and Finite State Machine 

One of the main technical achievements of the project was the implementation of the burger cooking system. This system was divided into several C# scripts responsible for stove activation, frying pan detection, ingredient behaviour and audiovisual feedback. 

The stove detects whether a frying pan is present and whether it has been turned on. When both conditions are met, the cooking process begins for the ingredient contained within the pan. 

I implemented a Finite State Machine (FSM) to manage the cooking behaviour of the burger patty. The four states include Raw, Cooking, Cooked and Burnt. Transitions between these states are determined by the amount of time the ingredient has spent cooking. 

The appearance of the patty changes throughout the cooking process, providing visual feedback to the player. A cooking progress interface, sizzling audio and steam particles were also implemented to communicate the current cooking status. 

Separating these responsibilities into individual scripts made the system easier to manage and debug. It also provided a foundation for potentially introducing additional cookable ingredients in the future. 

Ingredient Preparation and Burger Assembly 

To introduce an additional level of interaction I implemented a lettuce preparation mechanic. The player uses a grabbable knife to cut a whole lettuce into individual leaves, which then can be used during burger assembly. 

The burger assembly system uses five XR Socket Interactors positioned on a grabbable plate. Each socket corresponds to a specific ingredient, the bottom bun, cooked patty, cheese, lettuce and top bun. 

A custom assembly script checks whether the required ingredients are present and whether the burger patty has reached the correct cooking state. 

A world-space user interface displays an ingredient checklist and provides instructions indicating which ingredient should be added next. This guides the player throughout the assembly process and reduces confusion regarding the objective. 

Once all five requirements have been satisfied, the player receives visual and audio feedback confirming that the burger has been successfully assembled. 

Serving System and User Feedback 

After assembling the burger the player must physically carry the plate to the serving station. 

A trigger collider detects the plate, while a script on the serving station checks whether the burger is complete and if the player has released it. These conditions are in place to prevent incomplete orders from being accepted or served accidentally while the plate is still being held. 

Successfully serving the burger awards the player ten points and triggers confetti, completion audio and the final completion interface. The player can then restart the application using a button that resets the scene in Unity. 

Additional feedback was implemented through controller haptics, cooking sounds and extractor fan audio. These features help communicate successful interactions and contribute to the overall immersion of the application. 

Limitations 

Although the application provides a complete gameplay experience, it currently supports only one burger order per playthrough. Future development could introduce multiple recipes, customer orders, time-based challenges and a more advanced scoring system. 

Technical Difficulties and Solutions 

One of the most significant difficulties encountered during development involved physics interactions between the player and assembled objects. When carrying a completed burger, the player would occasionally be propelled backwards or through the surrounding environment. By testing each ingredient individually, I identified the lettuce as the cause. Adjusting its physics layer prevented unwanted collisions with the player, improving my understanding of Unity's collision matrix and Rigidbody interactions. 

Another difficulty involved the completion interface, where the XR controller ray wasn't able to interact with the interfaces restart button. After investigating the canvas, raycaster and EventSystem configurations I realised the issue was with the UI input module. After correcting the EventSystems configuration allowed the player to interact with the interface successfully. 

Personal Reflection and Conclusion 

Throughout this project, I developed a stronger understanding of VR Interaction systems, physics, event-driven programming and the importance of user feedback in VR applications. One of the most valuable lessons was the importance of testing individual mechanics before combining them into larger systems. Several issues only became apparent when otherwise functional mechanics interacted with one another. 

Although debugging these problems was sometimes challenging, resolving them improved my confidence in developing VR applications independently. Overall, I am satisfied with the completed prototype and the range of technical skills demonstrated throughout its development. 

  
