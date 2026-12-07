# GDIM 31 Final: 2D
## Devlogs
### Milestone 1

An issue I ran into while coding was getting the specific animations to play when I wanted them to. I was working on this in the Player class in the update method to ensure that the game is constantly checking and updating what animation the player should be playing. Specifically after jumping, I was not able to get the walk animation to play again after landing and switching to the idle animation. 

I realized the reason for this was the if statements I was using. I had originally had it where the code would only check if the player was not moving vertically to trigger the idle animation after the player jumped. This made the idle animation play even when the player was walking because this if statement did not consider horizontal movement which is when the player should have the walk animation. I fixed this issue by making sure to add another condition to the if statement saying that the player also must not be moving horizontally after jumping to play the idle animation rather than the walk animation. 


#### Report 1

https://pearl-carp.itch.io/milestone-1-2d

The mechanics are working really well so far! The only thing I noticed is that when I hit space to kick the hot dog on the first platform, even when the player is still on the floor, the object still disapears as if it has gotten kicked. Maybe something to do with the sizing of the collider? But overall its really good!! :D

#### Report 2

https://muphone.itch.io/gdim-31-final-milestone-1 

Hii the game looks really good so far! :D Something I noticed was that the objects don't explode and the points dont get updated which I'm guessing is just a work in progress! Other than that I havent noticed any other issues! It seems you've already tackled issues like double jumping and even the animations!

### Milestone 2

One thing I struggled with while coding was how everytime I started the game, the explosion vfx and the sound effect would play. I did not realize this until I implemented the sound feature because I could not originally see the explode vfx when the game started as it was not in frame. I realized that what could have caused this is that the function Explode() in Kickable.cs was running at the start of the game because I had implemented both the explosion vfx appearing and the sound effect playing in this method. I looked back at my code and realized that I had called the Explode() function in the OnCollisionEnter2D function if a kickable item first collided with either LeftKick or RightKick and then collided with something else. I did this by setting a boolean variable as true when the kickable object collided with LeftKick or RightKick and if that boolean variable was true, the Explode() method would execute. 

I originally thought that the issue was that maybe the variable I had assigned to true when there was a collision with RightKick or LeftKick was accidentally set to true from when the game started. I checked, but it looked like I had actually set the variable to false in the Start() method so I ruled that out. Then I looked at the Hierarchy in Unity and I realized that my RightKick game object was set as enabled momentarily during the start of the game. The RightKick game object was enabled so it had collided with one of the kickable items and so when the code registered that, it set the boolean variable, that I had used to determine if the kickable object had collided with RightKick or LeftKick, to true, which triggered the if statement that checked if that variable was true and played the explosion vfx and the explosion sound effect. To fix this, I just had to make sure that both the RightKick and the LeftKick game objects were disabled at the beginning of the game. I could have either done this by unchecking them in the inspector or used SetActive(false) in the Start() method to ensure that it is disabled at the beginning of the game!

#### Report 1

https://deeel.itch.io/gdim-31-final

Hii! The game was really smooth and I think it looked really cool! Some things I noticed was that I was not able to find the objects that needed to be checked off in the checklist, so I was not able to confirm that the checklist mechanic works. I think the beer game object is also shaking at the front of the screen and is not able to be reached by the player. But the movement of the character animations look really smooth and transition well!! :D

#### Report 2

https://nalzaar.itch.io/gdim-31-final-2d-mile 

Hii! I love the environment and all the mechanics work really well! I couldn't see much issues but one thing I noticed was that sprite images for the second two objects on the checklist seem to be a little off scale wise. Also when the player jumps it does not seem to have its own animation but the fact that it doesn’t do the idle animation does show that the jump triggers a different animation. But other than that everything seems good! Good Job!! :D

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)