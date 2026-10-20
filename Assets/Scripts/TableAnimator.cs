using UnityEngine;

public class TableAnimator : StateMachineBehaviour
{
	private static readonly int GameReadyHash = Animator.StringToHash("gameReady");
	private static readonly int GameRestartHash = Animator.StringToHash("gameRestart");
	private static readonly int GameStartHash = Animator.StringToHash("gameStart");

	// OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
	override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (stateInfo.IsName("StayDown"))
		{

		}
		else if (stateInfo.IsName("SlideUp"))
		{

		}
		else if (stateInfo.IsName("StayUp"))
		{

		}
	}

	// OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
	override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (stateInfo.IsName("StayDown"))
		{
			if (GlobalState.Instance.isGameReady)
			{
				animator.SetTrigger(GameStartHash);
			}
		}
		else if (stateInfo.IsName("SlideUp"))
		{

		}
		else if (stateInfo.IsName("StayUp"))
		{

		}
	}

	// OnStateExit is called when a transition ends and the state machine finishes evaluating this state
	//override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	//{
	//    
	//}

	// OnStateMove is called right after Animator.OnAnimatorMove()
	//override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	//{
	//    // Implement code that processes and affects root motion
	//}

	// OnStateIK is called right after Animator.OnAnimatorIK()
	//override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	//{
	//    // Implement code that sets up animation IK (inverse kinematics)
	//}
}
