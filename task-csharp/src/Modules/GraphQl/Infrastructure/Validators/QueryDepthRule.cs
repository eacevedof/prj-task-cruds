using System.Threading.Tasks;
using GraphQL.Validation;
using GraphQLParser.AST;
using TaskCSharp.Modules.Shared.GraphQl;

namespace TaskCSharp.Modules.GraphQl.Infrastructure.Validators;

/// <summary>
/// Query depth validation rule.
/// Mirrors PHP: QueryDepthRule (webonyx QueryDepth)
/// </summary>
public sealed class QueryDepthRule : IValidationRule
{
    private readonly int _maxDepth;

    public QueryDepthRule(int maxDepth = GraphQlEnum.MAX_QUERY_DEPTH) => _maxDepth = maxDepth;

    public ValueTask<INodeVisitor?> GetPreNodeVisitorAsync(ValidationContext context)
    {
        var queryDepthVisitor = new QueryDepthVisitor(_maxDepth);
        return ValueTask.FromResult<INodeVisitor?>(queryDepthVisitor);
    }

    public ValueTask<IVariableVisitor?> GetVariableVisitorAsync(ValidationContext context) =>
        ValueTask.FromResult<IVariableVisitor?>(null);

    public ValueTask<INodeVisitor?> GetPostNodeVisitorAsync(ValidationContext context) =>
        ValueTask.FromResult<INodeVisitor?>(null);

    private sealed class QueryDepthVisitor : INodeVisitor
    {
        private readonly int _maxDepth;
        private int _currentDepth;

        public QueryDepthVisitor(int maxDepth) => _maxDepth = maxDepth;

        public ValueTask EnterAsync(ASTNode node, ValidationContext context)
        {
            if (node is GraphQLField field)
            {
                _currentDepth++;
                if (_currentDepth > _maxDepth)
                {
                    context.ReportError(new ValidationError(
                        context.Document.Source,
                        GraphQlEnum.ERROR_CODE_QUERY_DEPTH_EXCEEDED,
                        $"Query depth exceeds maximum of {_maxDepth}",
                        field));
                }
            }
            return ValueTask.CompletedTask;
        }

        public ValueTask LeaveAsync(ASTNode node, ValidationContext context)
        {
            if (node is GraphQLField)
                _currentDepth--;
            return ValueTask.CompletedTask;
        }
    }
}
