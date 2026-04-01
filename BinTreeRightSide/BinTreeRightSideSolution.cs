namespace BinTreeRightSide
{
    internal class BinTreeRightSideSolution
    {
        public IList<int> RightSideView(TreeNode root)
        {
            List<int> result = new List<int>();
            result = VIAGO(root, result,0);
            return result;

        }

        public List<int> VIAGO(TreeNode curr, List<int> num,int n) {
            if (curr == null)
            {
                return num;
            }

            if (n >= num.Count)
            {
                num.Add(curr.val);
            }
            else
            {
                num[n] = curr.val;
            }

            List<int> rNums = VIAGO(curr.left, num, n + 1);
            List<int> lnums = VIAGO(curr.right, rNums,n + 1);

            return rNums;
        
        }
    }

    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
}
