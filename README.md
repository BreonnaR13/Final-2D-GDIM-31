# GDIM 31 Final: 2D
## Devlogs
### Milestone 1

An issue I ran into while coding was getting the specific animations to play when I wanted them to. I was working on this in the Player class in the update method to ensure that the game is constantly checking and updating what animation the player should be playing. Specifically after jumping, I was not able to get the walk animation to play again after landing and switching to the idle animation. 

I realized the reason for this was the if statements I was using. I had originally had it where the code would only check if the player was not moving vertically to trigger the idle animation after the player jumped. This made the idle animation play even when the player was walking because this if statement did not consider horizontal movement which is when the player should have the walk animation. I fixed this issue by making sure to add another condition to the if statement saying that the player also must not be moving horizontally after jumping to play the idle animation rather than the walk animation. 


after jumping it would stay at idle even when walking

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1

https://pearl-carp.itch.io/milestone-1-2d

The mechanics are working really well so far! The only thing I noticed is that when I hit space to kick the hot dog on the first platform, even when the player is still on the floor, the object still disapears as if it has gotten kicked. Maybe something to do with the sizing of the collider? But overall its really good!! :D

#### Report 2

https://muphone.itch.io/gdim-31-final-milestone-1 

Hii the game looks really good so far! :D Something I noticed was that the objects don't explode and the points dont get updated which I'm guessing is just a work in progress! Other than that I havent noticed any other issues! It seems you've already tackled issues like double jumping and even the animations!

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)