using BinTreeRightSide;

Console.WriteLine("Hello, World!");
BinTreeRightSideSolution solution = new BinTreeRightSideSolution();
// root = [1,2,3,4,null,null,null,5]
TreeNode nf = new TreeNode(1);
nf.left = new TreeNode(2);
nf.right = new TreeNode(3);
nf.left.left = new TreeNode(4);
nf.left.left.left = new TreeNode(5);
solution.RightSideView(nf);